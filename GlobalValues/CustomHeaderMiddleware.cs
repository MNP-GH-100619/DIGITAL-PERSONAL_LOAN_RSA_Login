using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace GlobalValues
{
    public class CustomHeaderMiddleware
    {
        private readonly RequestDelegate _next; 
        public CustomHeaderMiddleware(RequestDelegate next)
        { 
            _next = next;
        }
        public async Task Invoke(HttpContext context) 
        {
            context.Response.OnStarting(() =>
            {
                context.Response.Headers.Remove("access-control-allow-credentials");
                context.Response.Headers.Remove("access-control-allow-origin");
                context.Response.Headers.Remove("vary");

                return Task.CompletedTask;
            }); 
            await _next(context); 
        }
    }
}
