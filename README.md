<div dir="rtl" lang="fa">

# Capfa — کپچای فارسی برای .NET 10

تولید و اعتبارسنجی تصویر کپچا با SkiaSharp روی ویندوز و لینوکس. نمونه وب و مستندات فارسی هستند. فونت‌های وزیرمتن و لاله‌زار داخل کتابخانه قرار دارند و نیازی به نصب فونت یا Fontconfig روی سرور نیست.

## اجرای نمونه

پیش‌نیاز: نسخه پایدار SDK دات‌نت ۱۰.

<div dir="ltr">

```sh
dotnet restore Capfa.sln
dotnet test Capfa.sln -c Release
dotnet run --project Capfa.Api --no-launch-profile --urls http://localhost:5220
```

</div>

صفحه نمونه: <http://localhost:5220/>. صفحه به سرویس بیرونی، CDN یا کتابخانه جاوااسکریپت وابسته نیست و در عرض کم به صورت افقی پیمایش می‌شود.

## اجرای Docker

از ریشه همین پوشه اجرا کنید:

<div dir="ltr">

```sh
docker compose up --build -d
```

</div>

صفحه نمونه: <http://localhost:8080/>. برای توقف:

<div dir="ltr">

```sh
docker compose down
```

</div>

ساخت و اجرای مستقیم:

<div dir="ltr">

```sh
docker build -f Capfa.Api/Dockerfile -t capfa:net10 .
docker run --rm -p 8080:8080 capfa:net10
```

</div>

تصویر نهایی از زمان‌اجرای رسمی ASP.NET 10 استفاده می‌کند، روی پورت ۸۰۸۰ گوش می‌دهد و با کاربر غیرریشه اجرا می‌شود. کتابخانه بومی لینوکسی SkiaSharp به همراه برنامه منتشر می‌شود؛ نصب بسته با apt لازم نیست.

تست‌های کتابخانه روی لینوکس:

<div dir="ltr">

```sh
docker build --target test -f Capfa.Api/Dockerfile -t capfa-tests:net10 .
```

</div>

برای اجرای مستقیم روی لینوکس x64:

<div dir="ltr">

```sh
dotnet publish Capfa.Api -c Release -r linux-x64 --self-contained false -o artifacts/linux-x64
cd artifacts/linux-x64
ASPNETCORE_URLS=http://0.0.0.0:8080 dotnet Capfa.Api.dll
```

</div>

روی میزبان باید زمان‌اجرای ASP.NET Core 10 نصب باشد. برای ARM64، شناسه انتشار را به linux-arm64 تغییر دهید؛ اجرای آن معماری باید روی میزبان مناسب آزموده شود.

## استفاده در برنامه

بسته NuGet را نصب کنید. [راهنمای مصرف‌کننده بسته](Capfa/README.md) شامل نمونه کامل ثبت سرویس، تولید و اعتبارسنجی است:

<div dir="ltr">

```sh
dotnet add package Capfa --version 2.1.0
```

</div>

ثبت سرویس:

<div dir="ltr">

```csharp
using Capfa;
using Capfa.Generator;

builder.Services.AddCaptcha(builder.Configuration, options =>
{
    options.CaptchaType = CaptchaType.NUMBER_FA;
    options.CodeLength = 4;
    options.ExpirySeconds = 60;
});
```

</div>

نمونه تنظیمات:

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
      "FontSize": 26,
      "Width": 150,
      "Height": 48,
      "BubbleCount": 2,
      "InterferenceLineCount": 2,
      "TextBold": true
    }
  }
}
```

</div>

در کنترلر، ICaptcha را تزریق کنید. پاسخ صحیح فقط سمت سرور نگهداری می‌شود؛ Code را به مرورگر برنگردانید:

<div dir="ltr">

```csharp
var data = captcha.Generate(captchaId);
// در حالت ثابت، خروجی JPEG است؛ در حالت متحرک GIF.
return File(data.Bytes, "image/jpeg");

// در درخواست بررسی فرم:
var valid = captcha.Validate(captchaId, userInput);
```

</div>

با Animation=true نوع محتوای پاسخ را image/gif قرار دهید. نمونه وب هر دو نوع را تشخیص می‌دهد و برای پاسخ کپچا، ذخیره در حافظه مرورگر را غیرفعال می‌کند.

اعتبارسنجی ارقام فارسی، عربی و لاتین را یکسان می‌داند؛ «ي/ی» و «ك/ک» هم یکسان می‌شوند. پس از پاسخ موفق، کپچا حذف می‌شود. پاسخ ناموفق نیز آن شناسه را باطل می‌کند. برای چند بار بررسی موفق، پارامتر removeIfSuccess را false قرار دهید.

## نوع‌های کپچا

| مقدار | نام | محتوا |
| --- | --- | --- |
| ۰ | DEFAULT | ترکیب حروف لاتین و ارقام |
| ۱ | PERSIAN | حروف فارسی |
| ۲ | NUMBER | ارقام لاتین |
| ۳ | NUMBER_FA | ارقام فارسی |
| ۴ | NUMBER_AR | ارقام عربی |
| ۵ | WORD | حروف کوچک و بزرگ لاتین |
| ۶ | WORD_LOWER | حروف کوچک لاتین |
| ۷ | WORD_UPPER | حروف بزرگ لاتین |
| ۸ | WORD_NUMBER_LOWER | حروف کوچک لاتین و ارقام |
| ۹ | WORD_NUMBER_UPPER | حروف بزرگ لاتین و ارقام |
| ۱۰ | ARITHMETIC | محاسبات با ارقام لاتین |
| ۱۱ | ARITHMETIC_FA | محاسبات با ارقام فارسی |

برای انتخاب تصادفی میان چند نوع، `CaptchaTypes` را مقدار دهید؛ در هر بار تولید یکی از آن‌ها انتخاب می‌شود (مثلاً `options.CaptchaTypes = [CaptchaType.NUMBER, CaptchaType.NUMBER_FA, CaptchaType.ARITHMETIC, CaptchaType.ARITHMETIC_FA];` یا در JSON: `"CaptchaTypes": ["NUMBER", "NUMBER_FA", "ARITHMETIC", "ARITHMETIC_FA"]`). اگر فهرست ترکیبی از نوع متنی و محاسباتی باشد، محاسبه همیشه دو عملوندی است.

در نوع‌های محاسباتی، عملوندهای جمع و تفریق تا دو رقم و عملوندهای ضرب تک‌رقمی‌اند و پاسخ همیشه بین ۰ تا ۱۰۰ است.

حروف فارسی به شکل مستقل، با فاصله و از راست به چپ نمایش داده می‌شوند؛ این حالت تولید واژه متصل فارسی نیست. ارقام و عبارت‌های ریاضی ترتیب چپ به راست دارند. فونت پیش‌فرض نوع‌های فارسی وزیرمتن است؛ لاله‌زار نیز از تمام حروف و ارقام مورد نیاز پشتیبانی می‌کند.

طول کد بین ۱ تا ۳۲ و تعداد عملوندها در حالت محاسباتی بین ۲ تا ۵ است. نتیجه تفریق دو عملوند منفی نمی‌شود؛ عبارت‌های بلندتر ممکن است پاسخ منفی داشته باشند. اندازه مجاز تصویر: عرض ۳۲ تا ۲۰۴۸ و ارتفاع ۲۴ تا ۵۱۲ پیکسل.

## فونت‌ها

| نام تنظیمات | فونت | کاربرد |
| --- | --- | --- |
| `Vazirmatn` | وزیرمتن | فارسی، ارقام فارسی و عربی، لاتین و محاسبات؛ پیش‌فرض |
| `Lalezar` | لاله‌زار | فارسی، ارقام فارسی و عربی، لاتین و محاسبات؛ با ظاهر ضخیم و نمایشی |

### فونت دلخواه از فایل

برای هر فونت دیگر، به جای نام، مسیر فایل `.ttf` یا `.otf` را بدهید. مسیر نسبی نسبت به پوشه خروجی برنامه خوانده می‌شود؛ فایل را با `CopyToOutputDirectory` کنار برنامه قرار دهید. هر فایل فقط یک بار بارگذاری می‌شود و نبودن فایل در اولین استفاده با خطای FileNotFoundException گزارش می‌شود و به فونت دیگری برنمی‌گردد. فونت باید همه نویسه‌های نوع کپچای انتخابی را داشته باشد.

<div dir="ltr">

```json
{ "CaptchaOptions": { "CaptchaType": "WORD_UPPER", "ImageOption": { "FontFamily": "fonts/MyFont.ttf" } } }
```

```csharp
options.ImageOption.FontFamily = DefaultFontFamilys.Instance.FromFile("fonts/MyFont.ttf");
```

</div>

مسیر فونت را فقط از تنظیمات یا کد خودتان بدهید، نه از ورودی کاربر. `GetFontFamily` فقط نام فونت داخلی را می‌پذیرد و مسیر فایل را باز نمی‌کند.

برای انتخاب لاله‌زار، مقدار `CaptchaOptions:ImageOption:FontFamily` را در تنظیمات به `Lalezar` تغییر دهید. در کد، فونت را پس از تعیین نوع کپچا تنظیم کنید:

<div dir="ltr">

```csharp
builder.Services.AddCaptcha(options =>
{
    options.CaptchaType = CaptchaType.PERSIAN;
    options.ImageOption.FontFamily = DefaultFontFamilys.Instance.Lalezar;
});
```

</div>

نام فونت در تنظیمات به بزرگی و کوچکی حروف حساس نیست. نام ناشناخته به وزیرمتن برمی‌گردد. در صفحه نمونه، هر دو فونت کنار هم نمایش داده می‌شوند.

## مسیرهای نمونه

- GET /captcha/base64: شناسه تصادفی سمت سرور و تصویر Base64؛ پاسخ فقط شامل id و imageBase64 و contentType است و Code را برنمی‌گرداند.
- GET /captcha?id=unique-id: تولید و ذخیره کپچا.
- GET /captcha/validate?id=unique-id&code=answer: بررسی و حذف پاسخ موفق.
- GET /captcha/validate2?id=unique-id&code=answer: بررسی بدون حذف پاسخ موفق.
- GET /captcha/dynamic?id=preview&type=NUMBER_FA&font=Vazirmatn: پیش‌نمایش بدون ذخیره پاسخ.
- GET /captcha/image: تصویر نمونه حروف فارسی.

مسیرهای بررسی GET برای سازگاری با نمونه قبلی حفظ شده‌اند. در برنامه اصلی، اعتبارسنجی کپچا را داخل همان درخواست POST ورود یا ثبت فرم انجام دهید.

برای نمایش خروجی Base64 در وب، مقدار src تصویر را از ترکیب زیر بسازید:

<div dir="ltr">

```javascript
img.src = `data:${response.contentType};base64,${response.imageBase64}`;
```

</div>

همان id را همراه پاسخ کاربر به سرور بفرستید. Base64 فقط قالب انتقال تصویر است. نمونه وب برای مسیرهای کپچا محدودیت نرخ ۲۰۰ درخواست در دقیقه برای هر IP دارد (پاسخ 429)؛ پشت پراکسی معکوس، UseForwardedHeaders را فعال کنید. خواندن و حذف پاسخ درون هر فرایند اتمیک است، پس دو درخواست هم‌زمان با یک پاسخ صحیح هر دو پذیرفته نمی‌شوند. برای چند نمونه برنامه با Redis مشترک، این تضمین برقرار نیست و به IStorage سفارشی با GETDEL نیاز دارید. مسیر validate2 پاسخ موفق را حذف نمی‌کند و فقط برای نمایش است؛ در برنامه واقعی از آن استفاده نکنید. کل شیء CaptchaData را به JSON تبدیل نکنید، چون Code حاوی پاسخ صحیح است.

حافظه پیش‌فرض درون هر فرایند است؛ با راه‌اندازی مجدد پاک می‌شود. برای چند نمونه برنامه، یک IDistributedCache مشترک مانند Redis ثبت کنید تا اعتبارسنجی به همان نمونه تولیدکننده وابسته نباشد. این پروژه اتصال Redis آماده یا رمز عبور پیش‌فرض ندارد.

## انتشار در NuGet

نسخه فعلی بسته `2.1.0` است ([تغییرات نسخه‌ها](CHANGELOG.md)) و به .NET 10 نیاز دارد. workflow در `.github/workflows/publish.yml` با تگ‌های `v*` اجرا می‌شود و فقط در صورت تطابق تگ با نسخه پروژه و موفقیت تست‌ها، بسته را منتشر می‌کند.

تنظیم اولیه اتصال GitHub به NuGet:

1. در تنظیمات مخزن GitHub، بخش Environments، محیط `release` را بسازید و secret با نام `NUGET_USER` را در آن قرار دهید؛ مقدار آن نام کاربری NuGet است، نه ایمیل یا API Key.
2. در [Trusted Publishing در NuGet](https://www.nuget.org/account/trustedpublishing)، یک policy با Repository Owner برابر `foadabdollahi`، Repository برابر `Capfa`، Workflow File برابر `publish.yml` و Environment برابر `release` بسازید. نام فایل را بدون مسیر وارد کنید و دسترسی انتشار بسته `Capfa` را به policy بدهید. مالک policy باید مالک بسته باشد.

احراز هویت با `NuGet/login@v1` و مجوز `id-token: write` انجام می‌شود؛ نیازی به ذخیره API Key دائمی نیست. پیش از اولین انتشار، ساخت محلی بسته را بررسی کنید:

<div dir="ltr">

```sh
dotnet pack Capfa/Capfa.csproj -c Release -o ./artifacts/nuget
```

</div>

پس از ساخت و تأیید policy، انتشار نسخه `2.0.0` با تگ `v2.0.0` انجام می‌شود. هر نسخه منتشرشده در NuGet تغییرناپذیر است؛ برای انتشار بعدی، نسخه پروژه و تگ باید هر دو افزایش یابند.

برای انتشار از آخرین commit، می‌توان workflow را از بخش Actions با Run workflow روی شاخه `main` اجرا کرد؛ ورودی `version` باید دقیقاً با نسخه پروژه، برای مثال `2.0.0`، برابر باشد.

## مجوز فونت

فقط دو فونت با مجوز آزاد قلم SIL همراه کتابخانه و بسته NuGet توزیع می‌شوند. متن اصلی مجوزها برای حفظ شرایط توزیع بدون ترجمه نگه داشته شده است:

- وزیرمتن: [متن مجوز](Capfa/fonts/OFL.txt).
- لاله‌زار: [متن مجوز](Capfa/fonts/Lalezar-OFL.txt) و [منبع فونت در مخزن Google Fonts](https://github.com/google/fonts/tree/main/ofl/lalezar).

## نتیجه تست‌ها

خروجی اجرای تست‌ها روی ویندوز، پس از ساخت با `dotnet build Capfa.sln -c Release`:

![نتیجه اجرای ۱۰۰ تست موفق Capfa](Capfa/assets/test-results.png)

## استفاده از هوش مصنوعی

بخشی از کد، تست‌ها، بازبینی امنیتی و مستندات این پروژه با کمک ابزارهای هوش مصنوعی (از جمله Claude Code) نوشته یا اصلاح شده است. همه تغییرات بازبینی و با تست‌های خودکار بررسی شده‌اند؛ با این حال پیش از استفاده عملیاتی، کد را خودتان بررسی کنید.

## مجوز

کد این پروژه با [مجوز MIT](LICENSE) منتشر شده است: استفاده، تغییر، انتشار مجدد و استفاده تجاری آزاد است، به شرط حفظ متن مجوز و نام صاحب اثر. فونت‌ها و کتابخانه‌های جانبی مجوز خود را دارند که در انتهای فایل [LICENSE](LICENSE) فهرست شده‌اند.

</div>
