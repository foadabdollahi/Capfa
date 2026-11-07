using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capfa.Generator.Image.Option
{
    public class CaptchaImageGeneratorOption
    {
        /// <summary>
        /// فعال بودن تصویر متحرک
        /// </summary>
        public bool Animation { get; set; } = false;
        /// <summary>
        /// رنگ پس‌زمینه
        /// </summary>
        public SKColor BackgroundColor { get; set; } = SKColors.White;
        /// <summary>
        /// رنگ متن
        /// </summary>
        public List<SKColor> ForegroundColors { get; set; }
        /// <summary>
        /// FontFamily
        /// </summary>
        public SKTypeface FontFamily { get; set;}= DefaultFontFamilys.Instance.Vazirmatn;
        /// <summary>
        /// اندازه فونت
        /// </summary>
        public float FontSize { get; set; } = 28;

        /// <summary>
        /// عرض کپچا
        /// </summary>
        public int Width { get; set; } = 130;
        /// <summary>
        /// ارتفاع کپچا
        /// </summary>
        public int Height { get; set; } = 48;
        /// <summary>
        /// حداقل شعاع حباب
        /// </summary>
        public int BubbleMinRadius { get; set; } = 3;
        /// <summary>
        /// حداکثر شعاع حباب
        /// </summary>
        public int BubbleMaxRadius { get; set; } = 8;
        /// <summary>
        /// تعداد حباب‌ها
        /// </summary>
        public int BubbleCount { get; set; } = 3;
        /// <summary>
        /// ضخامت لبه حباب
        /// </summary>
        public float BubbleThickness { get; set; } = 1;
        /// <summary>
        /// تعداد خطوط مزاحم
        /// </summary>
        public int InterferenceLineCount { get; set; } = 1;
        /// <summary>
        /// تأخیر هر فریم؛ فقط در حالت متحرک
        /// </summary>
        public int FrameDelay { get; set; } = 300;
        /// <summary>
        /// کیفیت تصویر ثابت
        /// </summary>
        public int Quality { get; set; } = 100;
        /// <summary>
        /// متن ضخیم
        /// </summary>
        public bool TextBold { get; set; } = false;
    }
}
