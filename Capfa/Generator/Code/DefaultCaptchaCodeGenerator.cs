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
        private readonly CaptchaType _captchaType;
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

        public DefaultCaptchaCodeGenerator(CaptchaType captchaType)
        {
            if (!Enum.IsDefined(captchaType))
                throw new ArgumentOutOfRangeException(nameof(captchaType), "نوع کپچا معتبر نیست.");
            _captchaType = captchaType;
        }

        /// <summary>در کپچای محاسباتی، طول برابر تعداد عملوندهاست.</summary>
        public (string renderText, string code) Generate(int length)
        {
            if (length < 1 || length > 32 || (_captchaType.IsArithmetic() && (length < 2 || length > 5)))
                throw new ArgumentOutOfRangeException(nameof(length), "طول کپچا باید بین ۱ تا ۳۲ و تعداد عملوندها بین ۲ تا ۵ باشد.");

            if (_captchaType.IsArithmetic())
                return GenerateArithmetic(length);

            var characters = TypeCharactersMap[_captchaType];
            var text = new StringBuilder(length);
            for (var i = 0; i < length; i++)
                text.Append(characters[RandomNumberGenerator.GetInt32(characters.Count)]);

            var renderText = text.ToString();
            return (renderText, Characters.Normalize(renderText));
        }

        private (string renderText, string code) GenerateArithmetic(int length)
        {
            var operands = new int[length];
            var operators = new char[length - 1];
            for (var i = 0; i < length; i++)
                operands[i] = RandomNumberGenerator.GetInt32(10);
            for (var i = 0; i < operators.Length; i++)
                operators[i] = "+-x"[RandomNumberGenerator.GetInt32(3)];

            // برای تفریق دو عدد، پاسخ منفی تولید نمی‌شود.
            if (length == 2 && operators[0] == '-' && operands[0] < operands[1])
                (operands[0], operands[1]) = (operands[1], operands[0]);

            var expression = new StringBuilder();
            expression.Append(operands[0].ToString(CultureInfo.InvariantCulture));
            for (var i = 0; i < operators.Length; i++)
                expression.Append(operators[i]).Append(operands[i + 1].ToString(CultureInfo.InvariantCulture));

            var result = ((int)EvaluationEngine.Evaluate(expression.ToString())).ToString(CultureInfo.InvariantCulture);
            var text = expression.Append("=?").ToString();
            if (_captchaType == CaptchaType.ARITHMETIC_FA)
                text = string.Concat(text.Select(c => c >= '0' && c <= '9' ? (char)('۰' + c - '0') : c));
            return (text, result);
        }
    }
}