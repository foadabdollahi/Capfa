using Capfa.Generator;
using Capfa.Storage;
using Capfa;
using Microsoft.Extensions.Options;

namespace Capfa.Api
{
    /// <summary>
    /// کپچای تصادفی
    /// </summary>
    public class RandomCaptcha : DefaultCaptcha
    {
        private static readonly Random random = Random.Shared;
        private static readonly CaptchaType[] captchaTypes = Enum.GetValues<CaptchaType>();

        public RandomCaptcha(IOptionsSnapshot<CaptchaOptions> options, IStorage storage) : base(options, storage)
        {
        }

        /// <summary>
        /// به‌روزرسانی تنظیمات
        /// </summary>
        /// <param name="options"></param>
        protected override void ChangeOptions(CaptchaOptions options)
        {
            // نوع تصادفی کپچا
            options.CaptchaType = captchaTypes[random.Next(0, captchaTypes.Length)];

            // در حالت محاسباتی، طول برابر تعداد عملوندهاست
            if (options.CaptchaType.IsArithmetic())
            {
                options.CodeLength = 2;
            }
            else
            {
                options.CodeLength = 4;
            }

            // برای حروف و ارقام فارسی از فونت وزیرمتن استفاده می‌شود
            if (options.CaptchaType.ContainsPersian())
            {
                options.ImageOption.FontFamily = DefaultFontFamilys.Instance.Vazirmatn;
                options.ImageOption.FontSize = 24;
            }
            else
            {
                options.ImageOption.FontFamily = DefaultFontFamilys.Instance.Lalezar;
            }

            // حالت ثابت یا متحرک به صورت تصادفی
            options.ImageOption.Animation = random.Next(2) == 0;

            // تعداد تصادفی خطوط مزاحم
            options.ImageOption.InterferenceLineCount = random.Next(1, 4);

            // تعداد تصادفی حباب‌ها
            options.ImageOption.BubbleCount = random.Next(1, 4);

            // تنظیمات دیگر...
        }
    }
}
