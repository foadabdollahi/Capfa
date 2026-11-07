using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capfa.Generator.Code
{
    public class Characters
    {
        /// <summary>یکسان‌سازی ارقام فارسی و عربی و حروف صفحه‌کلید عربی برای اعتبارسنجی.</summary>
        public static string Normalize(string value)
        {
            if (value == null) return null;
            return string.Concat(value.Select(c =>
                c >= '۰' && c <= '۹' ? (char)('0' + c - '۰') :
                c >= '٠' && c <= '٩' ? (char)('0' + c - '٠') :
                c == 'ي' ? 'ی' : c == 'ك' ? 'ک' : c));
        }
        /// <summary>
        /// حروف کوچک لاتین
        /// </summary>
        public static List<char> WORD_LOWER = new List<char> { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'k', 'm', 'n', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };

        /// <summary>
        /// حروف بزرگ لاتین
        /// </summary>
        public static List<char> WORD_UPPER = new List<char> { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'J', 'K', 'M', 'N', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z' };

        /// <summary>
        /// فارسی
        /// </summary>
        public static List<char> PERSIAN = "ابپتثجچحخدذرزژسشصضطظعغفقکگلمنوهی".ToList();

        /// <summary>
        /// رقم
        /// </summary>
        public static List<char> NUMBER = new List<char> { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };

        /// <summary>
        /// ارقام فارسی
        /// </summary>
        public static List<char> NUMBER_FA = "۰۱۲۳۴۵۶۷۸۹".ToList();

        /// <summary>
        /// ارقام عربی
        /// </summary>
        public static List<char> NUMBER_AR = "٠١٢٣٤٥٦٧٨٩".ToList();

        /// <summary>
        /// ترکیب حروف لاتین و ارقام
        /// </summary>
        public static List<char> DEFAULT
        {
            get
            {
                var letters = new List<char>();
                letters.AddRange(NUMBER);
                letters.AddRange(WORD_LOWER);
                letters.AddRange(WORD_UPPER);
                return letters;
            }
        }

        /// <summary>
        /// ترکیب حروف کوچک و بزرگ لاتین
        /// </summary>
        public static List<char> WORD
        {
            get
            {
                var letters = new List<char>();
                letters.AddRange(WORD_LOWER);
                letters.AddRange(WORD_UPPER);
                return letters;
            }
        }

        /// <summary>
        /// حروف کوچک لاتین و ارقام
        /// </summary>
        public static List<char> WORD_NUMBER_LOWER
        {
            get
            {
                var letters = new List<char>();
                letters.AddRange(NUMBER);
                letters.AddRange(WORD_LOWER);
                return letters;
            }
        }

        /// <summary>
        /// حروف بزرگ لاتین و ارقام
        /// </summary>
        public static List<char> WORD_NUMBER_UPPER
        {
            get
            {
                var letters = new List<char>();
                letters.AddRange(NUMBER);
                letters.AddRange(WORD_UPPER);
                return letters;
            }
        }
    }
}