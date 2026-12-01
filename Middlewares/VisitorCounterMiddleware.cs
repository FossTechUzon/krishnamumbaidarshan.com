using FossTech.Data;
using FossTech.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FossTech.Middlewares
{
    public class VisitorCounterMiddleware
    {
        private readonly RequestDelegate _requestDelegate;
        private readonly ILogger<VisitorCounterMiddleware> _logger;

        public VisitorCounterMiddleware(RequestDelegate requestDelegate, ILogger<VisitorCounterMiddleware> logger)
        {
            _requestDelegate = requestDelegate;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context, IServiceProvider serviceProvider)
        {
            // Track visitor — wrapped in try/catch so any DB error NEVER breaks the request
            try
            {
                var dbContext = serviceProvider.GetRequiredService<ApplicationDbContext>();

                string remoteIpAddress = context.Connection.RemoteIpAddress?.MapToIPv4().ToString() ?? "unknown";

                if (context.Request.Headers.ContainsKey("X-Forwarded-For"))
                {
                    remoteIpAddress = context.Request.Headers["X-Forwarded-For"].ToString();
                }

                var visitor = await dbContext.Visitors.FirstOrDefaultAsync(x => x.ClientIp == remoteIpAddress);

                if (visitor == null)
                {
                    dbContext.Add(new Visitor
                    {
                        ClientIp = remoteIpAddress,
                        CountOfVisit = 1
                    });
                }
                else
                {
                    visitor.CountOfVisit = visitor.CountOfVisit + 1;
                    dbContext.Update(visitor);
                }

                dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                // Log but never crash the request pipeline
                _logger.LogWarning(ex, "VisitorCounterMiddleware: Failed to track visitor. Request will continue normally.");
            }

            // Always continue to the next middleware
            await _requestDelegate(context);
        }
    }
}
