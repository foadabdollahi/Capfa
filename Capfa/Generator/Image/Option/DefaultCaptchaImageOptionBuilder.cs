using Capfa.Generator;
using Capfa.Generator.Code;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capfa.Generator.Image.Option
{
    public class DefaultCaptchaImageOptionBuilder : ICaptchaImageOptionBuilder
    {
        private CaptchaImageGeneratorOption _option = new CaptchaImageGeneratorOption();

        public static DefaultCaptchaImageOptionBuilder Create()
        { 
            return new DefaultCaptchaImageOptionBuilder();
        }

        /// <summary>
        /// رنگ پس‌زمینه
        /// </summary>
        /// <param name="backgroundColor"></param>
        /// <returns></returns>
        [Obsolete("نام اشتباه است؛ از BackgroundColor استفاده کنید.")]
        public DefaultCaptchaImageOptionBuilder CaptchaType(SKColor backgroundColor) => BackgroundColor(backgroundColor);

        public DefaultCaptchaImageOptionBuilder BackgroundColor(SKColor backgroundColor)
        {
            this._option.BackgroundColor = backgroundColor;
            return this;
        }

        /// <summary>
        /// فونت
        /// </summary>
        /// <param name="fontFamily"></param>
        /// <returns></returns>
        public DefaultCaptchaImageOptionBuilder FontFamily(SKTypeface fontFamily)
        {
            this._option.FontFamily = fontFamily;
            return this;
        }

        /// <summary>
        /// اندازه فونت
        /// </summary>
        /// <param name="fontSize"></param>
        /// <returns></returns>
        [Obsolete("نام اشتباه است؛ از FontSize استفاده کنید.")]
        public DefaultCaptchaImageOptionBuilder FontFamily(float fontSize) => FontSize(fontSize);

        public DefaultCaptchaImageOptionBuilder FontSize(float fontSize)
        {
            this._option.FontSize = fontSize;
            return this;
        }

        /// <summary>
        /// عرض و ارتفاع کپچا
        /// </summary>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <returns></returns>
        public DefaultCaptchaImageOptionBuilder Size(int width, int height)
        {
            this._option.Width = width;
            this._option.Height = height;
            return this;
        }

        /// <summary>
        /// تعداد حباب‌ها
        /// </summary>
        /// <param name="bubbleCount"></param>
        /// <returns></returns>
        public DefaultCaptchaImageOptionBuilder BubbleCount(int bubbleCount)
        {
            this._option.BubbleCount = bubbleCount;
            return this;
        }

        /// <summary>
        /// ضخامت لبه حباب
        /// </summary>
        /// <param name="bubbleThickness"></param>
        /// <returns></returns>
        [Obsolete("نام اشتباه است؛ از BubbleThickness استفاده کنید.")]
        public DefaultCaptchaImageOptionBuilder BubbleCount(float bubbleThickness) => BubbleThickness(bubbleThickness);

        public DefaultCaptchaImageOptionBuilder BubbleThickness(float bubbleThickness)
        {
            this._option.BubbleThickness = bubbleThickness;
            return this;
        }

        /// <summary>
        /// تعداد خطوط مزاحم
        /// </summary>
        /// <param name="drawInterferenceLine"></param>
        /// <returns></returns>
        public DefaultCaptchaImageOptionBuilder InterferenceLineCount(int interferenceLineCount)
        {
            this._option.InterferenceLineCount = interferenceLineCount;
            return this;
        }


        public CaptchaImageGeneratorOption Build()
        {
            return this._option;
        }
    }
}
