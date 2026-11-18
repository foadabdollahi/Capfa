<div dir="rtl" lang="fa">

# Capfa — کپچای فارسی برای .NET

کتابخانه تولید و اعتبارسنجی کپچای تصویری برای .NET 10، با پشتیبانی از حروف و ارقام فارسی، عربی و لاتین و عبارت‌های محاسباتی. تصاویر با SkiaSharp تولید می‌شوند و می‌توانند JPEG ثابت یا GIF متحرک باشند.

فونت‌های وزیرمتن و لاله‌زار داخل بسته قرار دارند. برای استفاده از آن‌ها به نصب فونت روی سرور نیازی نیست. وابستگی بومی SkiaSharp برای لینوکس نیز همراه وابستگی‌های بسته دریافت می‌شود.

## نمونه تصاویر

نمونه خروجی واقعی کتابخانه برای ارقام و حروف فارسی، عبارت محاسباتی، ارقام عربی و حروف لاتین:

![نمونه کپچاهای فارسی، محاسباتی، عربی و لاتین Capfa](https://raw.githubusercontent.com/foadabdollahi/Capfa/main/Capfa/assets/captcha-examples.png)

## نصب

پروژه مصرف‌کننده باید .NET 10 را هدف بگیرد:

<div dir="ltr">

```sh
dotnet add package Capfa --version 2.0.0
```

</div>

## شروع سریع در ASP.NET Core

نمونه زیر محتوای کامل `Program.cs` یک پروژه ASP.NET Core است. مسیر اول، شناسه تصادفی و تصویر را برمی‌گرداند؛ مسیر دوم، پاسخ کاربر را در سمت سرور بررسی می‌کند:

<div dir="ltr">

```csharp
using Capfa;
using Capfa.Generator;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCaptcha(options =>
{
    options.CaptchaType = CaptchaType.NUMBER_FA;
    options.CodeLength = 4;
    options.ExpirySeconds = 60;
    options.ImageOption.Animation = false;
});

var app = builder.Build();

app.MapGet("/captcha", (ICaptcha captcha, HttpResponse response) =>
{
    response.Headers.CacheControl = "no-store";
    var id = Guid.NewGuid().ToString("N");
    var data = captcha.Generate(id);

    return Results.Ok(new
    {
        id = data.Id,
        imageBase64 = data.Base64,
        contentType = "image/jpeg"
    });
});

app.MapPost("/captcha/validate", (CaptchaAnswer input, ICaptcha captcha) =>
{
    if (string.IsNullOrWhiteSpace(input.Id) || input.Id.Length > 128 ||
        string.IsNullOrWhiteSpace(input.Code) || input.Code.Length > 32)
    {
        return Results.BadRequest();
    }

    return Results.Ok(new { valid = captcha.Validate(input.Id, input.Code) });
});

app.Run();

public record CaptchaAnswer(string Id, string Code);
```

</div>

برای نمایش تصویر در مرورگر، مقدار `src` را به شکل زیر بسازید و همان `id` را همراه پاسخ کاربر ارسال کنید:

<div dir="ltr">

```javascript
const response = await fetch("/captcha");
const captcha = await response.json();
document.querySelector("#captcha-image").src =
  `data:${captcha.contentType};base64,${captcha.imageBase64}`;
```

```json
{
  "id": "شناسه دریافت‌شده از سرور",
  "code": "پاسخ واردشده توسط کاربر"
}
```

</div>

بدنه JSON بالا را به `POST /captcha/validate` ارسال کنید. در فرم واقعی ورود یا ثبت‌نام، `Validate` را داخل همان درخواست POST عملیات اصلی صدا بزنید؛ نتیجه اعتبارسنجی در مرورگر نباید مجوز انجام عملیات باشد.

`CaptchaData.Code` پاسخ صحیح است. هرگز کل `CaptchaData` یا فیلد `Code` آن را به کاربر برنگردانید.

## استفاده از ICaptcha

پس از `AddCaptcha`، سرویس `ICaptcha` را در کنترلر یا سرویس دارای scope تزریق کنید:

<div dir="ltr">

```csharp
CaptchaData data = captcha.Generate(captchaId);
bool valid = captcha.Validate(captchaId, userInput);

// Override the expiry for this captcha only.
CaptchaData shortLived = captcha.Generate(otherId, expirySeconds: 30);
```

</div>

شناسه‌ها را در سمت سرور و به صورت تصادفی و غیرقابل حدس بسازید. تولید دوباره با یک شناسه، پاسخ قبلی همان شناسه را جایگزین می‌کند.

- پاسخ موفق به صورت پیش‌فرض کپچا را حذف می‌کند؛ تلاش بعدی با همان شناسه نامعتبر است.
- پاسخ ناموفق نیز کپچا را حذف می‌کند؛ پس از آن تصویر و شناسه جدید بگیرید.
- برای نگه داشتن پاسخ پس از اعتبارسنجی موفق، از `Validate(captchaId, userInput, removeIfSuccess: false)` استفاده کنید. این گزینه مانع حذف پاسخ ناموفق نمی‌شود.
- ارقام فارسی، عربی و لاتین و حروف «ي/ی» و «ك/ک» هنگام مقایسه یکسان‌سازی می‌شوند. حساسیت به بزرگی و کوچکی حروف با `IgnoreCase` کنترل می‌شود و به صورت پیش‌فرض غیرفعال است.

## تنظیمات از appsettings.json

به جای ثبت تنظیمات نمونه شروع سریع، از `builder.Services.AddCaptcha(builder.Configuration)` استفاده کنید:

<div dir="ltr">

```json
{
  "CaptchaOptions": {
    "CaptchaType": "ARITHMETIC_FA",
    "CodeLength": 2,
    "ExpirySeconds": 60,
    "IgnoreCase": true,
    "StoreageKeyPrefix": "captcha:",
    "ImageOption": {
      "Animation": false,
      "FontFamily": "Vazirmatn",
      "FontSize": 28,
      "Width": 150,
      "Height": 48,
      "BubbleCount": 3,
      "InterferenceLineCount": 1,
      "TextBold": false
    }
  }
}
```

</div>

نام `StoreageKeyPrefix` با همین املا بخشی از API کتابخانه است. تنظیمات را می‌توان با `AddCaptcha(builder.Configuration, options => { ... })` نیز ترکیب کرد؛ مقادیر تعیین‌شده در callback بر تنظیمات فایل اولویت دارند.

## نوع‌های کپچا

| مقدار CaptchaType | محتوا |
| --- | --- |
| `DEFAULT` | حروف کوچک و بزرگ لاتین و ارقام |
| `PERSIAN` | حروف فارسی |
| `NUMBER` | ارقام لاتین |
| `NUMBER_FA` | ارقام فارسی |
| `NUMBER_AR` | ارقام عربی |
| `WORD` | حروف کوچک و بزرگ لاتین |
| `WORD_LOWER` | حروف کوچک لاتین |
| `WORD_UPPER` | حروف بزرگ لاتین |
| `WORD_NUMBER_LOWER` | حروف کوچک لاتین و ارقام |
| `WORD_NUMBER_UPPER` | حروف بزرگ لاتین و ارقام |
| `ARITHMETIC` | عبارت محاسباتی با ارقام لاتین |
| `ARITHMETIC_FA` | عبارت محاسباتی با ارقام فارسی |

برای انتخاب تصادفی میان چند نوع، `CaptchaTypes` را مقدار دهید؛ در هر بار تولید یکی از آن‌ها انتخاب می‌شود (مثلاً `options.CaptchaTypes = [CaptchaType.NUMBER, CaptchaType.NUMBER_FA, CaptchaType.ARITHMETIC, CaptchaType.ARITHMETIC_FA];` یا در JSON: `"CaptchaTypes": ["NUMBER", "NUMBER_FA", "ARITHMETIC", "ARITHMETIC_FA"]`). اگر فهرست ترکیبی از نوع متنی و محاسباتی باشد، محاسبه همیشه دو عملوندی است.

در نوع‌های محاسباتی، عملوندهای جمع و تفریق تا دو رقم و عملوندهای ضرب تک‌رقمی‌اند و پاسخ همیشه بین ۰ تا ۱۰۰ است.

`CodeLength` در نوع‌های متنی بین ۱ تا ۳۲ است؛ در نوع‌های محاسباتی تعداد عملوندها را مشخص می‌کند و باید بین ۲ تا ۵ باشد. عرض تصویر باید بین ۳۲ تا ۲۰۴۸ و ارتفاع بین ۲۴ تا ۵۱۲ پیکسل باشد.

حروف فارسی به صورت جدا از هم و از راست به چپ نمایش داده می‌شوند. ارقام و عبارت‌های محاسباتی ترتیب چپ به راست دارند.

## فونت و تصویر متحرک

وزیرمتن فونت پیش‌فرض است و `Lalezar` هم داخل بسته قرار دارد. برای هر فونت دیگر، در `FontFamily` مسیر فایل `.ttf` یا `.otf` را بدهید (مسیر نسبی نسبت به پوشه خروجی برنامه) یا در کد از `DefaultFontFamilys.Instance.FromFile("fonts/MyFont.ttf")` استفاده کنید. مسیر فونت را هرگز از ورودی کاربر نگیرید.

در تنظیمات JSON، `FontFamily` نام فونت داخلی یا مسیر فایل فونت است. در کد، آن را پس از انتخاب نوع کپچا تعیین کنید:

<div dir="ltr">

```csharp
builder.Services.AddCaptcha(options =>
{
    options.CaptchaType = CaptchaType.PERSIAN;
    options.ImageOption.FontFamily = DefaultFontFamilys.Instance.Lalezar;
    options.ImageOption.Animation = true;
    options.ImageOption.FrameDelay = 300;
});
```

</div>

با `Animation = true` خروجی GIF است؛ در پاسخ HTTP یا فیلد `contentType` نمونه شروع سریع از `image/gif` استفاده کنید. خروجی ثابت JPEG است و نوع محتوای آن `image/jpeg` است. `FrameDelay` تأخیر هر فریم را به میلی‌ثانیه مشخص می‌کند.

## ذخیره‌سازی و استقرار

`AddCaptcha` حافظه موقت درون‌فرایندی را از طریق `IDistributedCache` ثبت می‌کند. راه‌اندازی مجدد برنامه پاسخ‌ها را پاک می‌کند. برای چند نمونه برنامه، یک پیاده‌سازی مشترک `IDistributedCache` مانند Redis ثبت کنید تا تولید و اعتبارسنجی به یک نمونه خاص وابسته نباشند.

محدودیت نرخ درخواست و اتصال شناسه کپچا به فرم یا نشست کاربر را در برنامه خود اعمال کنید. خواندن و حذف پاسخ درون هر فرایند اتمیک است و یک پاسخ صحیح در درخواست‌های هم‌زمان فقط یک بار پذیرفته می‌شود. برای چند نمونه برنامه با Redis مشترک، IStorage سفارشی با عملیات اتمیک مانند GETDEL لازم است.

کد کتابخانه با مجوز MIT منتشر شده است (فایل `LICENSE` در بسته). مجوز فونت‌های وزیرمتن و لاله‌زار (SIL Open Font License) در پوشه `licenses` داخل بسته موجود است. بخشی از این کتابخانه با کمک ابزارهای هوش مصنوعی نوشته و بازبینی شده است. کد منبع و نمونه وب در [مخزن Capfa](https://github.com/foadabdollahi/Capfa) قرار دارند.

</div>
