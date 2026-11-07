using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capfa
{   
    public interface ICaptcha
    {
        /// <summary>
        /// تولید کپچا
        /// </summary>
        /// <param name="captchaId">شناسه کپچا</param>
        /// <param name="expirySeconds">مدت اعتبار؛ در صورت خالی بودن از تنظیمات خوانده می‌شود</param>
        /// <returns></returns>
        CaptchaData Generate(string captchaId, int? expirySeconds = null);

        /// <summary>
        /// اعتبارسنجی
        /// </summary>
        /// <param name="captchaId">شناسه کپچا</param>
        /// <param name="code">کد واردشده توسط کاربر</param>
        /// <param name="removeIfSuccess">حذف از حافظه پس از اعتبارسنجی موفق</param>
        /// <returns></returns>
        bool Validate(string captchaId, string code, bool removeIfSuccess = true);
    }
}
