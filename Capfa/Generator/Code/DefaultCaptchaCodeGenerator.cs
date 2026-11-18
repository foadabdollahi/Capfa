using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Linq;

namespace Capfa.Generator.Code
{
    public class DefaultCaptchaCodeGenerator : ICaptchaCodeGenerator
    {
        private readonly CaptchaType[] _captchaTypes;
        private static readonly EvaluationEngine EvaluationEngine = new EvaluationEngine();
        private static readonly Dictionary<CaptchaType, List<char>> TypeCharactersMap = new()
        {
            { CaptchaType.DEFAULT, Characters.DEFAULT },
            { CaptchaType.PERSIAN, Characters.PERSIAN },
            { CaptchaType.NUMBER, Characters.NUMBER },
            { CaptchaType.NUMBER_FA, Characters.NUMBER_FA },
            { CaptchaType.NUMBER_AR, Characters.NUMBER_AR },
            { CaptchaType.WORD_NUMBER_LOWER, Characters.WORD_NUMBER_LOWER },
            { CaptchaType.WORD_NUMBER_UPPER, Characters.WORD_NUMBER_UPPER },
            { CaptchaType.WORD, Characters.WORD },
            { CaptchaType.WORD_LOWER, Characters.WORD_LOWER },
            { CaptchaType.WORD_UPPER, Characters.WORD_UPPER }
        };

        public DefaultCaptchaCodeGenerator() : this(CaptchaType.DEFAULT) { }

        public DefaultCaptchaCodeGenerator(CaptchaType captchaType) : this(new[] { captchaType }) { }

        /// <summary>در هر بار تولید، یکی از نوع‌ها به صورت تصادفی انتخاب می‌شود.</summary>
        public DefaultCaptchaCodeGenerator(params CaptchaType[] captchaTypes)
        {
            if (captchaTypes == null || captchaTypes.Length == 0 || !captchaTypes.All(Enum.IsDefined))
                throw new ArgumentOutOfRangeException(nameof(captchaTypes), "نوع کپچا معتبر نیست.");
            _captchaTypes = captchaTypes.ToArray();
        }

        /// <summary>در کپچای محاسباتی، طول برابر تعداد عملوندهاست؛ در فهرست ترکیبی از نوع متنی و محاسباتی، محاسبه همیشه دو عملوندی است.</summary>
        public (string renderText, string code) Generate(int length)
        {
            var captchaType = _captchaTypes[RandomNumberGenerator.GetInt32(_captchaTypes.Length)];
            if (captchaType.IsArithmetic() && _captchaTypes.Any(t => !t.IsArithmetic()))
                length = 2;

            if (length < 1 || length > 32 || (captchaType.IsArithmetic() && (length < 2 || length > 5)))
                throw new ArgumentOutOfRangeException(nameof(length), "طول کپچا باید بین ۱ تا ۳۲ و تعداد عملوندها بین ۲ تا ۵ باشد.");

            if (captchaType.IsArithmetic())
                return GenerateArithmetic(captchaType, length);

            var characters = TypeCharactersMap[captchaType];
            var text = new StringBuilder(length);
            for (var i = 0; i < length; i++)
                text.Append(characters[RandomNumberGenerator.GetInt32(characters.Count)]);

            var renderText = text.ToString();
            return (renderText, Characters.Normalize(renderText));
        }

        /// <summary>
        /// عملوندهای جمع و تفریق تا دو رقم و عملوندهای ضرب تک‌رقمی‌اند؛ پاسخ همیشه بین ۰ تا ۱۰۰ است.
        /// </summary>
        private static (string renderText, string code) GenerateArithmetic(CaptchaType captchaType, int length)
        {
            var operands = new int[length];
            var operators = new char[length - 1];
            StringBuilder expression;
            int result;
            do
            {
                for (var i = 0; i < operators.Length; i++)
                    operators[i] = "+-x"[RandomNumberGenerator.GetInt32(3)];
                for (var i = 0; i < length; i++)
                {
                    var nextToMultiply = (i > 0 && operators[i - 1] == 'x') || (i < operators.Length && operators[i] == 'x');
                    operands[i] = RandomNumberGenerator.GetInt32(nextToMultiply ? 10 : 100);
                }

                expression = new StringBuilder();
                expression.Append(operands[0].ToString(CultureInfo.InvariantCulture));
                for (var i = 0; i < operators.Length; i++)
                    expression.Append(operators[i]).Append(operands[i + 1].ToString(CultureInfo.InvariantCulture));
                result = (int)EvaluationEngine.Evaluate(expression.ToString());
            } while (result < 0 || result > 100); // ponytail: نمونه‌گیری مجدد؛ در بدترین حالت (۵ عملوند) چند ده تلاش کافی است.

            var text = expression.Append("=?").ToString();
            if (captchaType == CaptchaType.ARITHMETIC_FA)
                text = string.Concat(text.Select(c => c >= '0' && c <= '9' ? (char)('۰' + c - '0') : c));
            return (text, result.ToString(CultureInfo.InvariantCulture));
        }
    }
}