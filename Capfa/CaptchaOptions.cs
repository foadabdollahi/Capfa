using Capfa.Generator;
using Capfa.Generator.Code;
using Capfa.Generator.Image;
using Capfa.Generator.Image.Option;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capfa
{
    public class CaptchaOptions
    {
        private const int DEFAULT_CODE_LENGTH = 4;
        private CaptchaType _captchaType = CaptchaType.DEFAULT;

        /// <summary>
        /// نوع کپچا
        /// </summary>
        public CaptchaType CaptchaType
        {
            get { return _captchaType; }
            set
            {
                if (value.IsArithmetic())
                {
                    if (this.CodeLength == DEFAULT_CODE_LENGTH)
                    {
                        this.CodeLength = 2;
                    }
                }

                if (value.ContainsPersian())
                {
                    this.ImageOption.FontFamily = DefaultFontFamilys.Instance.Vazirmatn;
                }

                _captchaType = value;
            }
        }

        private CaptchaType[] _captchaTypes;

        /// <summary>
        /// نوع‌های کپچا برای انتخاب تصادفی؛ در صورت مقداردهی، در هر بار تولید یکی از آن‌ها انتخاب می‌شود و CaptchaType نادیده گرفته می‌شود.
        /// در فهرست ترکیبی از نوع متنی و محاسباتی، محاسبه همیشه دو عملوندی است.
        /// </summary>
        public CaptchaType[] CaptchaTypes
        {
            get { return _captchaTypes; }
            set
            {
                if (value != null && value.Length > 0)
                {
                    if (value.All(t => t.IsArithmetic()) && this.CodeLength == DEFAULT_CODE_LENGTH)
                    {
                        this.CodeLength = 2;
                    }

                    if (value.Any(t => t.ContainsPersian()))
                    {
                        this.ImageOption.FontFamily = DefaultFontFamilys.Instance.Vazirmatn;
                    }
                }

                _captchaTypes = value;
            }
        }

        /// <summary>نوع‌هایی که مولد کد از میان آن‌ها انتخاب می‌کند.</summary>
        internal CaptchaType[] EffectiveCaptchaTypes =>
            _captchaTypes != null && _captchaTypes.Length > 0 ? _captchaTypes : new[] { _captchaType };

        /// <summary>
        /// طول کپچا؛ در انواع محاسباتی برابر تعداد عملوندهاست
        /// </summary>
        public int CodeLength { get; set; } = DEFAULT_CODE_LENGTH;

        /// <summary>
        /// مدت اعتبار
        /// </summary>
        public int ExpirySeconds { get; set; } = 60;

        /// <summary>
        /// نادیده گرفتن بزرگی و کوچکی حروف در اعتبارسنجی
        /// </summary>
        public bool IgnoreCase { get; set; } = true;

        /// <summary>
        /// پیشوند کلید ذخیره‌سازی
        /// </summary>
        public string StoreageKeyPrefix { get; set; }

        /// <summary>
        /// تنظیمات تصویر
        /// </summary>
        public CaptchaImageGeneratorOption ImageOption { get; set; } = new CaptchaImageGeneratorOption();
    }
}