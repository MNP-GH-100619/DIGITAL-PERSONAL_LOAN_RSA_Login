
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.Swagger;
using System;
using System.Collections.Concurrent;
using System.Net;
using System.Threading.Tasks;

namespace LMSAPIGen
{
    public class Startup
    {
        public Startup(IConfiguration configuration) { Configuration = configuration; }
        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            // MVC for ASP.NET Core 2.1
            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_1);

            // --- Swagger (minimal, no JWT) ---
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "LMSAPIGen",
                    Version = "v1"
                });
            });
            //services.AddSwaggerGen(options =>
            //{
            //    options.SwaggerDoc("v1", new Info { Title = "LMSAPIGen", Version = "v1" });
            //});

            // --- Login rate limiter (singleton) ---
            // Defaults to 5 requests per 1 minute window per IP
            services.AddSingleton<LoginRateLimiter>();

            // (Optional) If you want CORS, uncomment and configure:
            services.AddCors(options =>
            {
                options.AddPolicy("LmsCors", builder =>
                {
                    builder
                        .WithOrigins(
                            "http://localhost:36440",
                            "http://localhost:5000",
                            "http://localhost:4200",
                            "https://mafildev.mactech.net.in",
                            "https://mafiltest.mactech.net.in",
                            "https://mac.mactech.net.in",
                            "https://gen.mactech.net.in",
                            "https://unsecurepl.manappuram.com"
                        )
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });
        }

        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
                app.UseDeveloperExceptionPage();
            else
                app.UseHsts();

            app.UseHttpsRedirection();

            // (Optional) If behind a reverse proxy/load balancer and you need the real client IP for rate-limiting,
            // uncomment forwarded headers and configure known proxies as needed.
            // using Microsoft.AspNetCore.HttpOverrides;
            // app.UseForwardedHeaders(new ForwardedHeadersOptions
            // {
            //     ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
            // });

            // (Optional) If you enabled CORS:
            // app.UseCors("LmsCors");

            // --- Apply login rate limiting ONLY to /api/auth/login ---
            app.UseWhen(
                ctx => ctx.Request.Path.StartsWithSegments("/api/auth/login", StringComparison.OrdinalIgnoreCase),
                branch => branch.UseMiddleware<LoginRateLimitMiddleware>());

            // --- Swagger ---
            app.UseSwagger();
            
            app.UseSwaggerUI(options =>
            {
                // IMPORTANT: use absolute path
                options.SwaggerEndpoint("../swagger/v1/swagger.json", "LMSAPIGen v1");
                options.RoutePrefix = "swagger"; // UI served at /swagger
                // If you prefer Swagger at the site root, use: options.RoutePrefix = string.Empty;
            });

            // --- MVC routing (call once, at end) ---
            app.UseMvc(routes =>
            {
                routes.MapRoute("default", "{controller=Home}/{action=Index}/{id?}");
            });
        }
    }

    // ========== Rate limiter (thread-safe, fixed window) ==========
    public class LoginRateLimiter
    {
        private class Counter
        {
            public DateTime WindowStart;
            public int Count;
        }

        private readonly ConcurrentDictionary<string, Counter> _counters =
            new ConcurrentDictionary<string, Counter>();

        private readonly TimeSpan _window;
        private readonly int _limit;

        /// <summary>
        /// Create a limiter with custom policy. Default: 5 requests per 1 minute.
        /// </summary>
        public LoginRateLimiter(int limit = 5, TimeSpan? window = null)
        {
            _limit = limit > 0 ? limit : 5;
            _window = window ?? TimeSpan.FromMinutes(1);
        }

        /// <summary>
        /// Checks and increments usage for the given key.
        /// Returns true if limited and outputs the remaining time to wait (Retry-After).
        /// </summary>
        public bool IsLimited(string key, out TimeSpan retryAfter)
        {
            var now = DateTime.UtcNow;

            var counter = _counters.GetOrAdd(key, _ => new Counter
            {
                WindowStart = now,
                Count = 0
            });

            lock (counter) // per-key lock to avoid race conditions
            {
                // If window elapsed, reset
                if (now - counter.WindowStart >= _window)
                {
                    counter.WindowStart = now;
                    counter.Count = 0;
                }

                // At/over limit => throttle
                if (counter.Count >= _limit)
                {
                    retryAfter = (counter.WindowStart + _window) - now;
                    if (retryAfter < TimeSpan.Zero) retryAfter = TimeSpan.Zero;
                    return true;
                }

                // Count this request
                counter.Count++;
                retryAfter = TimeSpan.Zero;
                return false;
            }
        }
    }

    // ========== Middleware to enforce the limiter on login route ==========
    public class LoginRateLimitMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly LoginRateLimiter _limiter;

        public LoginRateLimitMiddleware(RequestDelegate next, LoginRateLimiter limiter)
        {
            _next = next;
            _limiter = limiter;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Identify caller; if behind proxy, enable forwarded headers in Startup.
            var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            // Key by IP (simple). You can combine with username inside the login action for stronger protection.
            var key = $"login:{ip}";

            if (_limiter.IsLimited(key, out var retryAfter))
            {
                context.Response.StatusCode = (int)HttpStatusCode.TooManyRequests; // 429
                context.Response.Headers["Retry-After"] = Math.Ceiling(retryAfter.TotalSeconds).ToString();
                await context.Response.WriteAsync("Too Many Requests");
                return;
            }

            await _next(context);
        }
    }
}
