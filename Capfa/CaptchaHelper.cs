using Capfa.Generator.Code;
using Capfa.Generator.Image;
using System;
using System.Collections.Generic;
using System.Text;

namespace Capfa
{
    /// <summary>
    /// توابع کمکی کپچا
    /// </summary>
    public class CaptchaHelper
    {
        private static CaptchaService CaptchaService;

        public static void Initialization(CaptchaService captchaService)
        {
            CaptchaService = captchaService;
        }

        /// <summary>
        /// تولید کپچا
        /// </summary>
        /// <param name="captchaId">شناسه کپچا</param>
        /// <param name="expirySeconds">مدت اعتبار؛ در صورت خالی بودن از تنظیمات خوانده می‌شود</param>
        /// <returns></returns>
        public static CaptchaData Generate(string captchaId, int? expirySeconds = null)
        {
            return CaptchaService.Generate(captchaId, expirySeconds);
        }

        /// <summary>
        /// اعتبارسنجی
        /// </summary>
        /// <param name="captchaId">شناسه کپچا</param>
        /// <param name="code">کد واردشده توسط کاربر</param>
        /// <param name="removeIfSuccess">حذف از حافظه پس از اعتبارسنجی موفق</param>
        /// <returns></returns>
        public static bool Validate(string captchaId, string code, bool removeIfSuccess = true)
        {
            return CaptchaService.Validate(captchaId, code, removeIfSuccess);
        }
    }
}
