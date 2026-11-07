using Capfa.Generator;
using Capfa.Storage;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Text;

namespace Capfa
{
    /// <summary>
    /// سازنده سرویس کپچا
    /// </summary>
    public class CaptchaServiceBuilder
    {
        private  CaptchaOptions CaptchaOptions;
        private  IStorage InnerStorage;

        public  CaptchaServiceBuilder()
        {
            CaptchaOptions = GenerateDefaultOptions();
            InnerStorage = new MemeoryStorage();
        }

        public static CaptchaServiceBuilder New()
        {
            return new CaptchaServiceBuilder();
        }

        /// <summary>
        /// تنظیمات پیش‌فرض
        /// </summary>
        /// <returns></returns>
        private CaptchaOptions GenerateDefaultOptions()
        {
            var options = new CaptchaOptions();
            options.ImageOption.Width = 98;
            options.ImageOption.Height = 35;
            options.ImageOption.ForegroundColors = DefaultColors.Instance.Colors;
            return options;
        }

        /// <summary>
        /// تعیین محل ذخیره‌سازی
        /// </summary>
        /// <param name="storage"></param>
        /// <returns></returns>
        public CaptchaServiceBuilder Storage(IStorage storage)
        {
            InnerStorage = storage;
            return this;
        }

        /// <summary>
        /// نوع کپچا
        /// </summary>
        /// <param name="captchaType"></param>
        /// <returns></returns>
        public CaptchaServiceBuilder CaptchaType(CaptchaType captchaType)
        {
            CaptchaOptions.CaptchaType = captchaType;
            return this;
        }

        /// <summary>
        /// طول کپچا؛ در انواع محاسباتی برابر تعداد عملوندهاست
        /// </summary>
        /// <param name="codeLength"></param>
        /// <returns></returns>
        public CaptchaServiceBuilder CodeLength(int codeLength)
        {
            CaptchaOptions.CodeLength = codeLength;
            return this;
        }

        /// <summary>
        /// مدت اعتبار
        /// </summary>
        /// <param name="expirySeconds"></param>
        /// <returns></returns>
        public CaptchaServiceBuilder ExpirySeconds(int expirySeconds)
        {
            CaptchaOptions.ExpirySeconds = expirySeconds;
            return this;
        }

        /// <summary>
        /// نادیده گرفتن بزرگی و کوچکی حروف در اعتبارسنجی
        /// </summary>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public CaptchaServiceBuilder CodeLength(bool ignoreCase)
        {
            CaptchaOptions.IgnoreCase = ignoreCase;
            return this;
        }

        /// <summary>
        /// پیشوند کلید ذخیره‌سازی
        /// </summary>
        /// <param name="storeageKeyPrefix"></param>
        /// <returns></returns>
        public CaptchaServiceBuilder StoreageKeyPrefix(string storeageKeyPrefix)
        {
            CaptchaOptions.StoreageKeyPrefix = storeageKeyPrefix;
            return this;
        }

        /// <summary>
        /// فعال بودن تصویر متحرک
        /// </summary>
        /// <param name="animation"></param>
        /// <returns></returns>
        public CaptchaServiceBuilder Animation(bool animation)
        {
            CaptchaOptions.ImageOption.Animation = animation;
            return this;
        }

        /// <summary>
        /// رنگ پس‌زمینه
        /// </summary>
        /// <param name="backgroundColor"></param>
        /// <returns></returns>
        public CaptchaServiceBuilder BackgroundColor(SKColor backgroundColor)
        {
            CaptchaOptions.ImageOption.BackgroundColor = backgroundColor;
            return this;
        }

        /// <summary>
        /// رنگ متن
        /// </summary>
        /// <param name="animation"></param>
        /// <returns></returns>
        public CaptchaServiceBuilder ForegroundColors(List<SKColor> foregroundColors)
        {
            CaptchaOptions.ImageOption.ForegroundColors = foregroundColors;
            return this;
        }

        /// <summary>
        /// FontFamily
        /// </summary>
        /// <param name="fontFamily"></param>
        /// <returns></returns>
        public CaptchaServiceBuilder FontFamily(SKTypeface fontFamily)
        {
            CaptchaOptions.ImageOption.FontFamily = fontFamily;
            return this;
        }

        /// <summary>
        /// اندازه فونت
        /// </summary>
        /// <param name="fontSize"></param>
        /// <returns></returns>
        public CaptchaServiceBuilder FontSize(float fontSize)
        {
            CaptchaOptions.ImageOption.FontSize = fontSize;
            return this;
        }

        /// <summary>
        /// عرض کپچا
        /// </summary>
        /// <param name="width"></param>
        /// <returns></returns>
        public CaptchaServiceBuilder Width(int width)
        {
            CaptchaOptions.ImageOption.Width = width;
            return this;
        }

        /// <summary>
        /// ارتفاع کپچا
        /// </summary>
        /// <param name="height"></param>
        /// <returns></returns>
        public CaptchaServiceBuilder Height(int height)
        {
            CaptchaOptions.ImageOption.Height = height;
            return this;
        }

        /// <summary>
        /// حداقل شعاع حباب
        /// </summary>
        /// <param name="bubbleMinRadius"></param>
        /// <returns></returns>
        public CaptchaServiceBuilder BubbleMinRadius(int bubbleMinRadius)
        {
            CaptchaOptions.ImageOption.BubbleMinRadius = bubbleMinRadius;
            return this;
        }

        /// <summary>
        /// حداقل شعاع حباب
        /// </summary>
        /// <param name="bubbleMaxRadius"></param>
        /// <returns></returns>
        public CaptchaServiceBuilder BubbleMaxRadius(int bubbleMaxRadius)
        {
            CaptchaOptions.ImageOption.BubbleMaxRadius = bubbleMaxRadius;
            return this;
        }

        /// <summary>
        /// تعداد حباب‌ها
        /// </summary>
        /// <param name="bubbleCount"></param>
        /// <returns></returns>
        public CaptchaServiceBuilder BubbleCount(int bubbleCount)
        {
            CaptchaOptions.ImageOption.BubbleCount = bubbleCount;
            return this;
        }

        /// <summary>
        /// ضخامت لبه حباب
        /// </summary>
        /// <param name="bubbleThickness"></param>
        /// <returns></returns>
        public CaptchaServiceBuilder BubbleThickness(float bubbleThickness)
        {
            CaptchaOptions.ImageOption.BubbleThickness = bubbleThickness;
            return this;
        }

        /// <summary>
        /// تعداد خطوط مزاحم
        /// </summary>
        /// <param name="interferenceLineCount"></param>
        /// <returns></returns>
        public CaptchaServiceBuilder InterferenceLineCount(int interferenceLineCount)
        {
            CaptchaOptions.ImageOption.InterferenceLineCount = interferenceLineCount;
            return this;
        }

        /// <summary>
        /// تأخیر هر فریم؛ فقط در حالت متحرک
        /// </summary>
        /// <param name="frameDelay"></param>
        /// <returns></returns>
        public CaptchaServiceBuilder FrameDelay(int frameDelay)
        {
            CaptchaOptions.ImageOption.FrameDelay = frameDelay;
            return this;
        }

        /// <summary>
        /// کیفیت تصویر
        /// </summary>
        /// <param name="quality"></param>
        /// <returns></returns>
        public CaptchaServiceBuilder Quality(int quality)
        {
            CaptchaOptions.ImageOption.Quality = quality;
            return this;
        }

        /// <summary>
        /// متن ضخیم
        /// </summary>
        /// <param name="textBold"></param>
        /// <returns></returns>
        public CaptchaServiceBuilder TextBold(bool textBold)
        {
            CaptchaOptions.ImageOption.TextBold = textBold;
            return this;
        }

        /// <summary>
        /// ساخت
        /// </summary>
        /// <returns></returns>
        public CaptchaService Build()
        {
            return new CaptchaService(CaptchaOptions, InnerStorage);
        }
    }
}
