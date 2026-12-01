using System;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace FossTech.Configurations
{
    public interface IPaytmConfiguration
    {
        string MerchantId { get; set; }
        string MerchantKey { get; set; }
        string Website { get; set; }
        string IndustryTypeId { get; set; }
        string ChannelId { get; set; }
        string BaseURL { get; set; }
        string CallbackUrl { get; set; }
    }

    public class PaytmConfiguration : IPaytmConfiguration
    {
        public string MerchantId { get; set; }
        public string MerchantKey { get; set; }
        public string Website { get; set; } = "DEFAULT";
        public string IndustryTypeId { get; set; } = "Retail";
        public string ChannelId { get; set; } = "WEB";
        public string BaseURL { get; set; } = "https://securegw.paytm.in";
        public string CallbackUrl { get; set; }
    }

    public class DynamicPaytmConfiguration : IPaytmConfiguration
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHostEnvironment _env;
        private readonly PaytmConfiguration _liveConfig;
        private readonly PaytmConfiguration _testConfig;

        public DynamicPaytmConfiguration(
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment env,
            IConfiguration configuration)
        {
            _httpContextAccessor = httpContextAccessor;
            _env = env;

            _liveConfig = new PaytmConfiguration();
            var liveSection = configuration.GetSection("PaytmConfiguration");
            if (liveSection.Exists())
            {
                liveSection.Bind(_liveConfig);
            }

            _testConfig = new PaytmConfiguration();

            var testSection = configuration.GetSection("PaytmTestConfiguration");
            if (testSection.Exists())
            {
                testSection.Bind(_testConfig);
            }
        }

        public bool IsLocalEnvironment()
        {
            if (_env != null && _env.IsDevelopment())
                return true;

            var host = _httpContextAccessor?.HttpContext?.Request?.Host.Host;
            if (!string.IsNullOrEmpty(host))
            {
                if (host.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
                    host.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase) ||
                    host.Equals("::1", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private IPaytmConfiguration ActiveConfig => IsLocalEnvironment() ? _testConfig : _liveConfig;

        public string MerchantId { get => ActiveConfig.MerchantId; set => ActiveConfig.MerchantId = value; }
        public string MerchantKey { get => ActiveConfig.MerchantKey; set => ActiveConfig.MerchantKey = value; }
        public string Website { get => ActiveConfig.Website; set => ActiveConfig.Website = value; }
        public string IndustryTypeId { get => ActiveConfig.IndustryTypeId; set => ActiveConfig.IndustryTypeId = value; }
        public string ChannelId { get => ActiveConfig.ChannelId; set => ActiveConfig.ChannelId = value; }
        public string BaseURL { get => ActiveConfig.BaseURL; set => ActiveConfig.BaseURL = value; }
        public string CallbackUrl { get => ActiveConfig.CallbackUrl; set => ActiveConfig.CallbackUrl = value; }
    }
}
