using Capfa.Generator.Code;
using Capfa.Generator.Image;
using Capfa.Storage;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capfa
{
    public class DefaultCaptcha : ICaptcha
    {
        protected CaptchaOptions _options;
        protected IStorage _storage;
        protected ICaptchaCodeGenerator _captchaCodeGenerator;
        protected ICaptchaImageGenerator _captchaImageGenerator;

        public DefaultCaptcha(IOptionsSnapshot<CaptchaOptions> options, IStorage storage)
        {
            _options = options.Value;
            _storage = storage;

            ChangeOptions(_options);

            _captchaCodeGenerator = new DefaultCaptchaCodeGenerator(_options.EffectiveCaptchaTypes);
            _captchaImageGenerator = new DefaultCaptchaImageGenerator();
        }

        // به‌روزرسانی تنظیمات
        protected virtual void ChangeOptions(CaptchaOptions options)
        { 
            
        }

        /// <summary>
        /// تولید کپچا
        /// </summary>
        /// <param name="captchaId">شناسه کپچا</param>
        /// <param name="expirySeconds">مدت اعتبار؛ در صورت خالی بودن از تنظیمات خوانده می‌شود</param>
        /// <returns></returns>
        public virtual CaptchaData Generate(string captchaId, int? expirySeconds = null)
        {
            var (renderText, code) = _captchaCodeGenerator.Generate(_options.CodeLength);
            var image = _captchaImageGenerator.Generate(renderText, _options.ImageOption);
            expirySeconds = expirySeconds.HasValue ? expirySeconds.Value : _options.ExpirySeconds;
            _storage.Set(captchaId, code, DateTimeOffset.UtcNow.AddSeconds(expirySeconds.Value));

            return new CaptchaData(captchaId, code, image);
        }

        /// <summary>
        /// اعتبارسنجی
        /// </summary>
        /// <param name="captchaId">شناسه کپچا</param>
        /// <param name="code">کد واردشده توسط کاربر</param>
        /// <param name="removeIfSuccess">حذف از حافظه پس از اعتبارسنجی موفق</param>
        /// <returns></returns>
        public virtual bool Validate(string captchaId, string code, bool removeIfSuccess = true) =>
            Check(_storage, _options.IgnoreCase, captchaId, code, removeIfSuccess);

        // ponytail: قفل سراسری خواندن و حذف را فقط درون یک فرایند اتمیک می‌کند؛ برای چند نمونه با Redis، IStorage سفارشی با GETDEL لازم است.
        private static readonly object ValidateLock = new();

        /// <summary>بررسی و حذف اتمیک؛ دو درخواست هم‌زمان با یک پاسخ صحیح هر دو پذیرفته نمی‌شوند.</summary>
        internal static bool Check(IStorage storage, bool ignoreCase, string captchaId, string code, bool removeIfSuccess)
        {
            if (string.IsNullOrWhiteSpace(captchaId)) return false;
            var comparisonType = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            lock (ValidateLock)
            {
                var val = storage.Get(captchaId);
                var success = !string.IsNullOrWhiteSpace(code) &&
                              !string.IsNullOrWhiteSpace(val) &&
                              string.Equals(Characters.Normalize(val), Characters.Normalize(code.Trim()), comparisonType);

                if (!success || removeIfSuccess)
                {
                    storage.Remove(captchaId);
                }

                return success;
            }
        }
    }
}