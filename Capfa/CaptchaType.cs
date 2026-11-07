using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capfa.Generator
{
    public enum CaptchaType
    {
        /// <summary>
        /// ترکیب حروف کوچک و بزرگ لاتین و ارقام
        /// </summary>
        DEFAULT=0,

        /// <summary>
        /// فارسی
        /// </summary>
        PERSIAN=1,

        /// <summary>
        /// رقم
        /// </summary>
        NUMBER=2,

        /// <summary>
        /// ارقام فارسی
        /// </summary>
        NUMBER_FA=3,

        /// <summary>
        /// ارقام عربی
        /// </summary>
        NUMBER_AR=4,

        /// <summary>
        /// حروف کوچک و بزرگ لاتین
        /// </summary>
        WORD=5,

        /// <summary>
        /// حروف کوچک لاتین
        /// </summary>
        WORD_LOWER=6,

        /// <summary>
        /// حروف بزرگ لاتین
        /// </summary>
        WORD_UPPER=7,

        /// <summary>
        /// حروف کوچک لاتین و ارقام
        /// </summary>
        WORD_NUMBER_LOWER=8,

        /// <summary>
        /// حروف بزرگ لاتین و ارقام
        /// </summary>
        WORD_NUMBER_UPPER=9,

        /// <summary>
        /// محاسبات عددی
        /// </summary>
        ARITHMETIC=10,

        /// <summary>
        /// محاسبات با ارقام فارسی
        /// </summary>
        ARITHMETIC_FA=11
    }
}