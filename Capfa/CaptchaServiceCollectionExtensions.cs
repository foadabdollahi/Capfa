using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using Capfa;
using Capfa.Storage;
using Capfa.Storeage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SkiaSharp;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class CaptchaServiceCollectionExtensions
    {
        public static IServiceCollection AddCaptcha(this IServiceCollection services)
        {
            return AddCaptcha(services, (IConfiguration)null);
        }

        public static IServiceCollection AddCaptcha(this IServiceCollection services, Action<CaptchaOptions> optionsAction)
        {
            return AddCaptcha(services, null, optionsAction);
        }

        public static IServiceCollection AddCaptcha(this IServiceCollection services, IConfiguration configuration, Action<CaptchaOptions> optionsAction = null)
        {
            var optionsBuilder = services.AddOptions<CaptchaOptions>();
            optionsBuilder.Configure<IServiceProvider>((options, provider) =>
                (configuration ?? provider.GetService<IConfiguration>())?.GetSection("CaptchaOptions").Bind(options));
            optionsBuilder.PostConfigure<IServiceProvider>((options, provider) =>
            {
                var resolvedConfiguration = configuration ?? provider.GetService<IConfiguration>();
                var fontFamily = resolvedConfiguration?.GetSection("CaptchaOptions:ImageOption:FontFamily")?.Value;
                if (!string.IsNullOrWhiteSpace(fontFamily))
                {
                    // نام فونت داخلی (Vazirmatn، Lalezar) یا مسیر فایل ttf/otf
                    options.ImageOption.FontFamily = DefaultFontFamilys.IsFontFile(fontFamily)
                        ? DefaultFontFamilys.Instance.FromFile(fontFamily)
                        : DefaultFontFamilys.Instance.GetFontFamily(fontFamily);
                }

                var backgroundColor = resolvedConfiguration?.GetSection("CaptchaOptions:ImageOption:BackgroundColor")?.Value;
                if (!string.IsNullOrWhiteSpace(backgroundColor))
                {
                    if (SKColor.TryParse(backgroundColor, out var color))
                    {
                        options.ImageOption.BackgroundColor = color;
                    }
                }

                var foregroudColors = resolvedConfiguration?.GetSection("CaptchaOptions:ImageOption:ForegroundColors")?.Value;
                if (!string.IsNullOrWhiteSpace(foregroudColors))
                {
                    var colors = foregroudColors.Split(',').ToList().Where(e => !string.IsNullOrEmpty(e));
                    foreach (var item in colors)
                    {
                        if (SKColor.TryParse(item, out var color))
                        {
                            if (options.ImageOption.ForegroundColors == null)
                            {
                                options.ImageOption.ForegroundColors = new List<SKColor>();
                            }
                            options.ImageOption.ForegroundColors.Add(color);
                        }
                    }
                }
                if (options.ImageOption.ForegroundColors == null || options.ImageOption.ForegroundColors.Count() == 0)
                {
                    // کپی؛ تغییر فهرست در تنظیمات نباید فهرست سراسری پیش‌فرض را بزرگ کند.
                    options.ImageOption.ForegroundColors = new List<SKColor>(DefaultColors.Instance.Colors);
                }
            });
            if (optionsAction != null) services.PostConfigure(optionsAction);

            services.AddScoped<ICaptcha, DefaultCaptcha>();
            services.AddScoped<IStorage, DefaultStorage>();
            services.AddDistributedMemoryCache();

            return services;
        }

        [Obsolete("از AddCaptcha استفاده کنید؛ حافظه موقت به صورت پیش‌فرض ثبت می‌شود", false)]
        public static IServiceCollection AddMemoryCacheCaptcha(this IServiceCollection services, IConfiguration configuration, Action<CaptchaOptions> optionsAction = null)
        {
            return services.AddCaptcha(configuration, optionsAction);
        }
    }
}
