using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using FossTech.Configurations;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace FossTech.Services
{
    public class RazorpayService
    {
        private readonly HttpClient _httpClient;
        private readonly IRazorPayConfiguration _config;

        public RazorpayService(HttpClient httpClient, IRazorPayConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
        }

        public async Task<(bool success, string orderId, string errorMessage)> CreateOrderAsync(
            int amountInPaise,
            string receipt,
            string currency = "INR",
            Dictionary<string, string> notes = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_config?.KeyID) || string.IsNullOrWhiteSpace(_config?.KeySecret))
                {
                    return (false, null, "Razorpay credentials are not configured.");
                }

                var authBytes = Encoding.ASCII.GetBytes($"{_config.KeyID.Trim()}:{_config.KeySecret.Trim()}");
                using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.razorpay.com/v1/orders");
                request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(authBytes));

                var payload = new Dictionary<string, object>
                {
                    { "amount", amountInPaise },
                    { "currency", currency },
                    { "receipt", receipt },
                    { "payment_capture", 1 }
                };

                if (notes != null && notes.Count > 0)
                {
                    payload["notes"] = notes;
                }

                request.Content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

                using var response = await _httpClient.SendAsync(request);
                var body = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"[Razorpay] CreateOrder failed ({response.StatusCode}): {body}");
                    try
                    {
                        var errJson = JObject.Parse(body);
                        var desc = errJson["error"]?["description"]?.ToString();
                        return (false, null, desc ?? "Failed to create Razorpay order.");
                    }
                    catch
                    {
                        return (false, null, "Failed to create Razorpay order.");
                    }
                }

                var json = JObject.Parse(body);
                var razorpayOrderId = json["id"]?.ToString();
                if (string.IsNullOrWhiteSpace(razorpayOrderId))
                {
                    return (false, null, "Razorpay did not return an order ID.");
                }

                return (true, razorpayOrderId, null);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Razorpay] Exception in CreateOrderAsync: {ex}");
                return (false, null, ex.Message);
            }
        }

        public bool VerifyPaymentSignature(string razorpayOrderId, string razorpayPaymentId, string razorpaySignature)
        {
            if (string.IsNullOrWhiteSpace(_config?.KeySecret) ||
                string.IsNullOrWhiteSpace(razorpayOrderId) ||
                string.IsNullOrWhiteSpace(razorpayPaymentId) ||
                string.IsNullOrWhiteSpace(razorpaySignature))
            {
                return false;
            }

            var payload = $"{razorpayOrderId.Trim()}|{razorpayPaymentId.Trim()}";
            var secretBytes = Encoding.UTF8.GetBytes(_config.KeySecret.Trim());
            var payloadBytes = Encoding.UTF8.GetBytes(payload);

            using var hmac = new HMACSHA256(secretBytes);
            var hashBytes = hmac.ComputeHash(payloadBytes);
            var generatedSignature = BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();

            var a = Encoding.UTF8.GetBytes(generatedSignature);
            var b = Encoding.UTF8.GetBytes(razorpaySignature.Trim().ToLowerInvariant());

            if (a.Length != b.Length)
            {
                return false;
            }

            return CryptographicOperations.FixedTimeEquals(a, b);
        }
    }
}
