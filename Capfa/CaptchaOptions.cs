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