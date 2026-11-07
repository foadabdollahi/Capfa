using Capfa.Generator.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capfa.Generator
{
    public static class CaptchaTypeExtensions
    {
        public static bool ContainsPersian(this CaptchaType captchaType)
        {
            return captchaType == CaptchaType.ARITHMETIC_FA ||
                   captchaType == CaptchaType.NUMBER_FA ||
                   captchaType == CaptchaType.NUMBER_AR ||
                   captchaType == CaptchaType.PERSIAN;
        }

        public static bool IsArithmetic(this CaptchaType captchaType)
        {
            return captchaType == CaptchaType.ARITHMETIC || captchaType == CaptchaType.ARITHMETIC_FA;
        }
    }
}
