using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using FossTech.Configurations;
using FossTech.Data;
using FossTech.Helpers;
using FossTech.Models;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace FossTech.Services
{
    public class PaytmService
    {
        private readonly HttpClient _httpClient;
        private readonly IPaytmConfiguration _config;
        private readonly ApplicationDbContext _context;

        public PaytmService(HttpClient httpClient, IPaytmConfiguration config, ApplicationDbContext context)
        {
            _httpClient = httpClient;
            _config = config;
            _context = context;
        }

        public async Task<string> InitiatePaymentAsync(string orderId, double amount, string mobileNumber, string email, string callbackUrl = null)
        {
            await Task.CompletedTask;
            return $"/BookNow/PaytmForm?orderId={orderId}";
        }

        public async Task<(bool Success, string TxnToken, string ErrorMessage)> GetTxnTokenAsync(string orderId, double amount, string mobileNumber, string email, string callbackUrl = null)
        {
            try
            {
                string formattedAmount = amount.ToString("0.00");
                string cleanMobile = !string.IsNullOrWhiteSpace(mobileNumber) ? new string(mobileNumber.Where(char.IsDigit).ToArray()) : "";
                string custId = !string.IsNullOrWhiteSpace(cleanMobile) && cleanMobile.Length >= 10 ? cleanMobile : $"CUST_{orderId}";
                string mid = (_config.MerchantId ?? "").Trim();
                string configuredWebsite = string.IsNullOrWhiteSpace(_config.Website) ? "WEBSTAGING" : _config.Website.Trim();
                string cbUrl = _config.CallbackUrl;
                if (!string.IsNullOrWhiteSpace(callbackUrl) && callbackUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase) && !callbackUrl.Contains("localhost", StringComparison.OrdinalIgnoreCase))
                {
                    cbUrl = callbackUrl;
                }
                if (string.IsNullOrWhiteSpace(cbUrl) || cbUrl.Contains("localhost", StringComparison.OrdinalIgnoreCase))
                {
                    cbUrl = "https://krishnamumbaidarshan.com/PaytmCallback";
                }

                var userInfo = new Dictionary<string, string>
                {
                    { "custId", custId }
                };

                if (!string.IsNullOrWhiteSpace(cleanMobile) && cleanMobile.Length == 10)
                {
                    userInfo["mobile"] = cleanMobile;
                }

                if (!string.IsNullOrWhiteSpace(email) && email.Contains("@"))
                {
                    userInfo["email"] = email.Trim();
                }

                string[] websiteVariants = new[] { configuredWebsite, "DEFAULT", "WEBSTAGING" }.Distinct().ToArray();
                string lastError = null;

                foreach (var website in websiteVariants)
                {
                    var bodyObj = new Dictionary<string, object>
                    {
                        { "requestType", "Payment" },
                        { "mid", mid },
                        { "websiteName", website },
                        { "orderId", orderId },
                        { "txnAmount", new Dictionary<string, string>
                            {
                                { "value", formattedAmount },
                                { "currency", "INR" }
                            }
                        },
                        { "userInfo", userInfo },
                        { "callbackUrl", cbUrl }
                    };

                    string bodyJson = JsonConvert.SerializeObject(bodyObj, Formatting.None);
                    string signature = PaytmChecksum.GenerateSignature(bodyJson, _config.MerchantKey.Trim());

                    var requestPayload = new
                    {
                        body = bodyObj,
                        head = new
                        {
                            signature = signature
                        }
                    };

                    string fullRequestJson = JsonConvert.SerializeObject(requestPayload, Formatting.None);
                    string baseUrl = (_config.BaseURL ?? "https://securegw-stage.paytm.in").TrimEnd('/');
                    string initiateUrl = $"{baseUrl}/theia/api/v1/initiateTransaction?mid={mid}&orderId={orderId}";

                    Console.WriteLine($"[Paytm] Attempting InitiateTransaction with website '{website}': {initiateUrl}");

                    using var requestMessage = new HttpRequestMessage(HttpMethod.Post, initiateUrl)
                    {
                        Content = new StringContent(fullRequestJson, Encoding.UTF8, "application/json")
                    };

                    var response = await _httpClient.SendAsync(requestMessage);
                    string responseBody = await response.Content.ReadAsStringAsync();

                    Console.WriteLine($"[Paytm] Response for website '{website}': {responseBody}");

                    try
                    {
                        var responseJson = JObject.Parse(responseBody);
                        string resultStatus = responseJson["body"]?["resultInfo"]?["resultStatus"]?.ToString();
                        string resultMsg = responseJson["body"]?["resultInfo"]?["resultMsg"]?.ToString();
                        string txnToken = responseJson["body"]?["txnToken"]?.ToString();

                        if (resultStatus == "S" && !string.IsNullOrEmpty(txnToken))
                        {
                            Console.WriteLine($"[Paytm] Successfully obtained txnToken using website '{website}'");
                            return (true, txnToken, null);
                        }

                        lastError = resultMsg ?? responseBody;
                    }
                    catch (Exception jsonEx)
                    {
                        lastError = $"Parse error: {jsonEx.Message}. Raw: {responseBody}";
                    }
                }

                return (false, null, lastError ?? "Failed to initiate Paytm transaction.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Paytm] Error in GetTxnTokenAsync: {ex}");
                return (false, null, ex.Message);
            }
        }

        public string GetShowPaymentPageUrl()
        {
            string baseUrl = (_config.BaseURL ?? "https://securegw-stage.paytm.in").TrimEnd('/');
            return $"{baseUrl}/theia/api/v1/showPaymentPage";
        }

        public Dictionary<string, string> GenerateFormParameters(string orderId, double amount, string mobileNumber, string email, string callbackUrl = null)
        {
            string formattedAmount = amount.ToString("0.00");
            string custId = string.IsNullOrWhiteSpace(mobileNumber) ? $"CUST_{orderId}" : mobileNumber.Trim();
            string cbUrl = string.IsNullOrWhiteSpace(callbackUrl) ? _config.CallbackUrl : callbackUrl;

            var paytmParams = new Dictionary<string, string>
            {
                { "MID", _config.MerchantId.Trim() },
                { "WEBSITE", (_config.Website ?? "WEBSTAGING").Trim() },
                { "INDUSTRY_TYPE_ID", (_config.IndustryTypeId ?? "Retail").Trim() },
                { "CHANNEL_ID", (_config.ChannelId ?? "WEB").Trim() },
                { "ORDER_ID", orderId },
                { "CUST_ID", custId },
                { "TXN_AMOUNT", formattedAmount },
                { "CALLBACK_URL", cbUrl }
            };

            if (!string.IsNullOrWhiteSpace(mobileNumber))
            {
                paytmParams.Add("MOBILE_NO", mobileNumber.Trim());
            }

            if (!string.IsNullOrWhiteSpace(email))
            {
                paytmParams.Add("EMAIL", email.Trim());
            }

            string checksum = PaytmChecksum.GenerateSignature(paytmParams, _config.MerchantKey.Trim());
            paytmParams.Add("CHECKSUMHASH", checksum);

            return paytmParams;
        }

        public string GetProcessUrl()
        {
            string baseUrl = (_config.BaseURL ?? "https://securegw-stage.paytm.in").TrimEnd('/');
            return $"{baseUrl}/order/process";
        }
    }
}
