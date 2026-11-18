using Capfa.Generator.Code;
using Capfa.Generator.Image;
using Capfa.Storage;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace Capfa
{
    public class CaptchaService
    {
        private CaptchaOptions CaptchaOptions;
        private IStorage Storage;

        /// <summary>
        /// سازنده
        /// </summary>
        /// <param name="captchaOptions"></param>
        public CaptchaService(CaptchaOptions captchaOptions, IStorage storage)
        {
            CaptchaOptions = captchaOptions;
            Storage = storage;
        }

        /// <summary>
        /// تولید کپچا
        /// </summary>
        /// <param name="captchaId">شناسه کپچا</param>
        /// <param name="expirySeconds">مدت اعتبار؛ در صورت خالی بودن از تنظیمات خوانده می‌شود</param>
        /// <returns></returns>
        public CaptchaData Generate(string captchaId, int? expirySeconds = null)
        {
            var _captchaCodeGenerator = new DefaultCaptchaCodeGenerator(CaptchaOptions.EffectiveCaptchaTypes);
            var _captchaImageGenerator = new DefaultCaptchaImageGenerator();

            var (renderText, code) = _captchaCodeGenerator.Generate(CaptchaOptions.CodeLength);
            var image = _captchaImageGenerator.Generate(renderText, CaptchaOptions.ImageOption);
            expirySeconds = expirySeconds.HasValue ? expirySeconds.Value : CaptchaOptions.ExpirySeconds;
            Storage.Set(captchaId, code, DateTimeOffset.UtcNow.AddSeconds(expirySeconds.Value));

            return new CaptchaData(captchaId, code, image);
        }

        /// <summary>
        /// اعتبارسنجی
        /// </summary>
        /// <param name="captchaId">شناسه کپچا</param>
        /// <param name="code">کد واردشده توسط کاربر</param>
        /// <param name="removeIfSuccess">حذف از حافظه پس از اعتبارسنجی موفق</param>
        /// <returns></returns>
        public bool Validate(string captchaId, string code, bool removeIfSuccess = true) =>
            DefaultCaptcha.Check(Storage, CaptchaOptions.IgnoreCase, captchaId, code, removeIfSuccess);
    }
}
