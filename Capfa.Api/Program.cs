using System.Threading.RateLimiting;
using Capfa;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCaptcha(builder.Configuration);
builder.Services.AddControllers();
// محدودیت نرخ برای جلوگیری از مصرف بی‌رویه CPU و حافظه؛ صفحه نمونه تا ۸۴ پیش‌نمایش هم‌زمان می‌خواهد.
// پشت پراکسی معکوس، UseForwardedHeaders را فعال کنید تا IP واقعی کاربر دیده شود.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("captcha", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 200, Window = TimeSpan.FromMinutes(1) }));
});

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRateLimiter();
app.MapControllers().RequireRateLimiting("captcha");
app.Run();
