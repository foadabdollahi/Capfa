using Capfa;
using Capfa.Generator;
using Capfa.Generator.Image;
using Capfa.Generator.Image.Option;
using Microsoft.AspNetCore.Mvc;

namespace Capfa.Api.Controllers
{
    [Route("captcha")]
    [ApiController]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class CaptchaController : ControllerBase
    {
        private readonly ICaptcha _captcha;

        public CaptchaController(ICaptcha captcha) => _captcha = captcha;

        [HttpGet]
        public IActionResult Captcha(string id)
        {
            if (!ValidId(id)) return BadRequest("شناسه کپچا باید بین ۱ تا ۱۲۸ نویسه باشد.");
            return CaptchaImage(_captcha.Generate(id).Bytes);
        }

        [HttpGet("base64")]
        public IActionResult Base64()
        {
            var id = Guid.NewGuid().ToString("N");
            var data = _captcha.Generate(id);
            return Ok(new { id, imageBase64 = data.Base64, contentType = ImageContentType(data.Bytes) });
        }

        /// <summary>مسیر GET برای سازگاری با نمونه قبلی حفظ شده است.</summary>
        [HttpGet("validate")]
        public ActionResult<bool> Validate(string id, string code)
        {
            if (!ValidId(id) || code.Length > 32) return BadRequest("شناسه یا کد معتبر نیست.");
            return _captcha.Validate(id, code);
        }

        [HttpGet("validate2")]
        public ActionResult<bool> Validate2(string id, string code)
        {
            if (!ValidId(id) || code.Length > 32) return BadRequest("شناسه یا کد معتبر نیست.");
            return _captcha.Validate(id, code, false);
        }

        /// <summary>نمایش نوع و فونت انتخاب‌شده بدون ذخیره پاسخ نمونه.</summary>
        [HttpGet("dynamic")]
        public IActionResult DynamicCaptcha(string id, string type, string font, bool textBold = true)
        {
            if (!ValidId(id) || !Enum.TryParse<CaptchaType>(type, true, out var captchaType) ||
                !Enum.IsDefined(captchaType))
                return BadRequest("شناسه یا نوع کپچا معتبر نیست.");

            var options = new CaptchaOptions { CaptchaType = captchaType };
            options.ImageOption.Width = 150;
            options.ImageOption.Height = 48;
            options.ImageOption.FontSize = 26;
            options.ImageOption.TextBold = textBold;
            options.ImageOption.FontFamily = captchaType.ContainsPersian() &&
                !string.Equals(font, "Lalezar", StringComparison.OrdinalIgnoreCase)
                ? DefaultFontFamilys.Instance.Vazirmatn
                : DefaultFontFamilys.Instance.GetFontFamily(font);
            var (text, _) = new Capfa.Generator.Code.DefaultCaptchaCodeGenerator(captchaType)
                .Generate(options.CodeLength);
            return CaptchaImage(new DefaultCaptchaImageGenerator().Generate(text, options.ImageOption));
        }

        [HttpGet("image")]
        public IActionResult Image() => CaptchaImage(new DefaultCaptchaImageGenerator()
            .Generate("سلام", new CaptchaImageGeneratorOption()));

        private static bool ValidId(string id) => !string.IsNullOrWhiteSpace(id) && id.Length <= 128;

        private FileContentResult CaptchaImage(byte[] bytes) => File(bytes, ImageContentType(bytes));

        private static string ImageContentType(byte[] bytes) =>
            bytes.Length >= 3 && bytes[0] == 'G' && bytes[1] == 'I' && bytes[2] == 'F'
                ? "image/gif" : "image/jpeg";
    }
}
