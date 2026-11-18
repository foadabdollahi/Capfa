using System.Globalization;
using Capfa;
using Capfa.Generator;
using Capfa.Generator.Code;
using Capfa.Generator.Image;
using Capfa.Generator.Image.Models;
using Capfa.Generator.Image.Option;
using Capfa.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SkiaSharp;
using Microsoft.AspNetCore.Mvc;
using Capfa.Api.Controllers;
using System.Text.Json;

namespace Capfa.Tests;

public class CaptchaTests
{
    public static IEnumerable<object[]> ImageCases =>
        from type in Enum.GetValues<CaptchaType>()
        from animation in new[] { false, true }
        from fontName in new[] { "Vazirmatn", "Lalezar" }
        select new object[] { type, animation, fontName };

    [Theory]
    [MemberData(nameof(ImageCases))]
    public void AllTypesRenderWithEmbeddedFonts(CaptchaType type, bool animation, string fontName)
    {
        var options = new CaptchaOptions { CaptchaType = type };
        if (type.ContainsPersian()) Assert.Equal("Vazirmatn", options.ImageOption.FontFamily.FamilyName);
        options.ImageOption.FontFamily = DefaultFontFamilys.Instance.GetFontFamily(fontName);
        options.ImageOption.Animation = animation;
        var (text, code) = new DefaultCaptchaCodeGenerator(type).Generate(options.CodeLength);
        var bytes = new DefaultCaptchaImageGenerator().Generate(text, options.ImageOption);
        using var data = SKData.CreateCopy(bytes);
        using var codec = SKCodec.Create(data);
        Assert.NotNull(codec);
        Assert.Equal(animation ? SKEncodedImageFormat.Gif : SKEncodedImageFormat.Jpeg, codec.EncodedFormat);
        Assert.Equal(options.ImageOption.Width, codec.Info.Width);
        Assert.Equal(options.ImageOption.Height, codec.Info.Height);
        if (animation) Assert.Equal(text.Length, codec.FrameCount);
        if (!type.IsArithmetic()) Assert.Equal(Characters.Normalize(text), code);
        if (type == CaptchaType.PERSIAN) Assert.All(text, c => Assert.Contains(c, Characters.PERSIAN));
        if (type == CaptchaType.NUMBER_FA) Assert.All(text, c => Assert.Contains(c, Characters.NUMBER_FA));
        if (type == CaptchaType.NUMBER_AR) Assert.All(text, c => Assert.Contains(c, Characters.NUMBER_AR));
    }

    [Theory]
    [InlineData("Vazirmatn", "Vazirmatn")]
    [InlineData("Lalezar", "Lalezar")]
    [InlineData("lalezar", "Lalezar")]
    [InlineData("Actionj", "Vazirmatn")]
    [InlineData("unknown", "Vazirmatn")]
    [InlineData("C:/Windows/Fonts/arial.ttf", "Vazirmatn")]
    public void FontsLoadFromResources(string name, string familyName) =>
        Assert.StartsWith(familyName, DefaultFontFamilys.Instance.GetFontFamily(name).FamilyName,
            StringComparison.OrdinalIgnoreCase);

    [Fact]
    public void OnlyFreeFontsAreEmbedded() =>
        Assert.Equal(new[] { "Capfa.fonts.Lalezar-Regular.ttf", "Capfa.fonts.Vazirmatn-Regular.ttf" },
            typeof(DefaultFontFamilys).Assembly.GetManifestResourceNames()
                .Where(name => name.EndsWith(".ttf", StringComparison.OrdinalIgnoreCase))
                .OrderBy(name => name, StringComparer.Ordinal));

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FontFileFromConfigurationIsLoadedOnceAndRenders(bool animation)
    {
        var path = Path.Combine(Path.GetTempPath(), $"capfa-{Guid.NewGuid():N}.ttf");
        using (var resource = typeof(DefaultFontFamilys).Assembly.GetManifestResourceStream("Capfa.fonts.Lalezar-Regular.ttf")!)
        using (var file = File.Create(path)) resource.CopyTo(file);
        try
        {
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["CaptchaOptions:CaptchaType"] = "NUMBER",
                ["CaptchaOptions:ImageOption:FontFamily"] = path,
                ["CaptchaOptions:ImageOption:Animation"] = animation.ToString()
            }).Build();
            using var provider = new ServiceCollection().AddCaptcha(configuration).BuildServiceProvider();
            SKTypeface Resolve()
            {
                using var scope = provider.CreateScope();
                return scope.ServiceProvider.GetRequiredService<IOptionsSnapshot<CaptchaOptions>>().Value.ImageOption.FontFamily;
            }
            var typeface = Resolve();
            Assert.Equal("Lalezar", typeface.FamilyName);
            Assert.Same(typeface, Resolve());
            using var scope = provider.CreateScope();
            Assert.NotEmpty(scope.ServiceProvider.GetRequiredService<ICaptcha>().Generate(Guid.NewGuid().ToString()).Bytes);
        }
        finally { File.Delete(path); }
    }

    [Fact]
    public void MissingFontFileFailsLoudly() =>
        Assert.Throws<FileNotFoundException>(() => DefaultFontFamilys.Instance.FromFile("no-such-font.ttf"));

    [Theory]
    [InlineData("Vazirmatn")]
    [InlineData("Lalezar")]
    public void PersianFontContainsEveryRequiredGlyph(string name)
    {
        using var font = new SKFont(DefaultFontFamilys.Instance.GetFontFamily(name));
        Assert.True(font.ContainsGlyphs(string.Concat(Characters.PERSIAN) + "۰۱۲۳۴۵۶۷۸۹٠١٢٣٤٥٦٧٨٩+-x=?"));
        Assert.Equal(name, font.Typeface.FamilyName);
    }

    [Theory]
    [InlineData("fa-IR")]
    [InlineData("ar-SA")]
    [InlineData("en-US")]
    public void PersianArithmeticKeepsTheCorrectAnswer(string culture)
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
            var generator = new DefaultCaptchaCodeGenerator(CaptchaType.ARITHMETIC_FA);
            for (var i = 0; i < 100; i++)
            {
                var (text, code) = generator.Generate(2);
                Assert.EndsWith("=?", text);
                Assert.Contains(text, c => c >= '۰' && c <= '۹');
                var expression = Characters.Normalize(text[..^2]);
                Assert.Equal(new EvaluationEngine().Evaluate(expression).ToString(CultureInfo.InvariantCulture), code);
                Assert.True(int.Parse(code, CultureInfo.InvariantCulture) >= 0);
            }
        }
        finally { CultureInfo.CurrentCulture = previous; }
    }

    [Theory]
    [InlineData(2)]
    [InlineData(5)]
    public void ArithmeticUsesTwoDigitOperandsAndStaysWithinZeroToHundred(int length)
    {
        var generator = new DefaultCaptchaCodeGenerator(CaptchaType.ARITHMETIC);
        var sawTwoDigits = false;
        for (var i = 0; i < 300; i++)
        {
            var (text, code) = generator.Generate(length);
            var expression = text[..^2];
            Assert.Equal(new EvaluationEngine().Evaluate(expression).ToString(CultureInfo.InvariantCulture), code);
            Assert.InRange(int.Parse(code, CultureInfo.InvariantCulture), 0, 100);
            var operands = expression.Split('+', '-');
            sawTwoDigits |= operands.Any(o => o.Length == 2 && !o.Contains('x'));
            Assert.All(operands.Where(o => o.Contains('x')).SelectMany(o => o.Split('x')), o => Assert.Single(o));
        }
        Assert.True(sawTwoDigits);
    }

    [Fact]
    public void CaptchaTypesPicksRandomlyAmongTheGivenTypes()
    {
        var options = new CaptchaOptions
        {
            CaptchaTypes = [CaptchaType.NUMBER, CaptchaType.NUMBER_FA, CaptchaType.ARITHMETIC, CaptchaType.ARITHMETIC_FA]
        };
        Assert.Equal("Vazirmatn", options.ImageOption.FontFamily.FamilyName);
        var generator = new DefaultCaptchaCodeGenerator(options.CaptchaTypes);
        var seen = new HashSet<string>();
        for (var i = 0; i < 400; i++)
        {
            var (text, code) = generator.Generate(options.CodeLength);
            var persian = text.Any(c => c >= '۰' && c <= '۹');
            var arithmetic = text.EndsWith("=?");
            seen.Add($"{persian}{arithmetic}");
            if (arithmetic) Assert.Equal(1, Characters.Normalize(text).Count(c => "+-x".Contains(c)));
            else Assert.Equal(4, text.Length);
            Assert.InRange(int.Parse(code, CultureInfo.InvariantCulture), 0, 9999);
        }
        Assert.Equal(4, seen.Count);
    }

    [Fact]
    public void CaptchaTypesBindFromConfiguration()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["CaptchaOptions:CaptchaTypes:0"] = "NUMBER_FA",
            ["CaptchaOptions:CaptchaTypes:1"] = "ARITHMETIC",
        }).Build();
        var services = new ServiceCollection();
        services.AddCaptcha(configuration);
        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<CaptchaOptions>>().Value;
        Assert.Equal([CaptchaType.NUMBER_FA, CaptchaType.ARITHMETIC], options.CaptchaTypes);
    }

    [Theory]
    [InlineData("۰۱۲۳۴۵۶۷۸۹", "0123456789")]
    [InlineData("٠١٢٣٤٥٦٧٨٩", "0123456789")]
    [InlineData("كي", "کی")]
    [InlineData("AbC", "AbC")]
    public void NormalizationAcceptsPersianAndArabicKeyboards(string input, string expected) =>
        Assert.Equal(expected, Characters.Normalize(input));

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BothServicesAcceptLocalizedAnswersAndConsumeSuccessfulCodes(bool useDependencyInjection)
    {
        var services = new ServiceCollection();
        services.AddCaptcha();
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var storage = scope.ServiceProvider.GetRequiredService<IStorage>();
        var defaultCaptcha = scope.ServiceProvider.GetRequiredService<ICaptcha>();
        var service = new CaptchaService(new CaptchaOptions(), storage);
        var id = Guid.NewGuid().ToString();
        storage.Set(id, "12", DateTimeOffset.UtcNow.AddMinutes(1));
        bool Validate(string code, bool remove = true) => useDependencyInjection
            ? defaultCaptcha.Validate(id, code, remove) : service.Validate(id, code, remove);
        Assert.True(Validate("۱۲", false));
        Assert.True(Validate("١٢"));
        Assert.False(Validate("12"));
        storage.Set(id, "کی", DateTimeOffset.UtcNow.AddMinutes(1));
        Assert.True(Validate("كي"));
        storage.Set(id, "12", DateTimeOffset.UtcNow.AddMinutes(1));
        Assert.False(Validate("13"));
        Assert.False(Validate("12"));
        storage.Set(id, "12", DateTimeOffset.UtcNow.AddSeconds(-1));
        Assert.False(Validate("12"));
    }

    [Fact]
    public void ParallelValidationAcceptsASolvedCaptchaOnlyOnce()
    {
        var services = new ServiceCollection();
        services.AddCaptcha();
        using var provider = services.BuildServiceProvider();
        var storage = provider.CreateScope().ServiceProvider.GetRequiredService<IStorage>();
        var service = new CaptchaService(new CaptchaOptions(), storage);
        for (var round = 0; round < 50; round++)
        {
            var id = Guid.NewGuid().ToString();
            storage.Set(id, "12", DateTimeOffset.UtcNow.AddMinutes(1));
            var accepted = 0;
            Parallel.For(0, 16, _ => { if (service.Validate(id, " ۱۲ ")) Interlocked.Increment(ref accepted); });
            Assert.Equal(1, accepted);
        }
    }

    [Theory]
    [InlineData("Vazirmatn")]
    [InlineData("Lalezar")]
    public void PersianConfigurationBindsAndGenerates(string fontName)
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["CaptchaOptions:CaptchaType"] = "NUMBER_FA",
            ["CaptchaOptions:CodeLength"] = "6",
            ["CaptchaOptions:ImageOption:FontFamily"] = fontName
        }).Build();
        var services = new ServiceCollection();
        services.AddCaptcha(configuration);
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        Assert.Equal(fontName, scope.ServiceProvider.GetRequiredService<IOptionsSnapshot<CaptchaOptions>>()
            .Value.ImageOption.FontFamily.FamilyName);
        var captcha = scope.ServiceProvider.GetRequiredService<ICaptcha>();
        var result = captcha.Generate(Guid.NewGuid().ToString());
        Assert.Equal(6, result.Code.Length);
        Assert.True(captcha.Validate(result.Id, result.Code));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RegistrationResolvesConfigurationFactoriesAndAppliesOverrides(bool withOverride)
    {
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(provider => new ConfigurationBuilder().AddInMemoryCollection(
            new Dictionary<string, string?> { ["CaptchaOptions:CodeLength"] = "6" }).Build());
        if (withOverride) services.AddCaptcha(options => options.CodeLength = 5);
        else services.AddCaptcha();
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        Assert.Equal(withOverride ? 5 : 6,
            scope.ServiceProvider.GetRequiredService<IOptionsSnapshot<CaptchaOptions>>().Value.CodeLength);
    }

    [Theory]
    [InlineData("invalid")]
    [InlineData("999")]
    public void PreviewRejectsUnknownTypes(string type)
    {
        using var provider = CreateProvider();
        using var scope = provider.CreateScope();
        var controller = new CaptchaController(scope.ServiceProvider.GetRequiredService<ICaptcha>());
        Assert.IsType<BadRequestObjectResult>(controller.DynamicCaptcha("preview", type, "Vazirmatn"));
    }

    [Theory]
    [InlineData("Vazirmatn")]
    [InlineData("Lalezar")]
    [InlineData("lalezar")]
    [InlineData("Actionj")]
    public void PreviewDoesNotOverwriteStoredChallengesAndReportsJpeg(string fontName)
    {
        using var provider = CreateProvider();
        using var scope = provider.CreateScope();
        var storage = scope.ServiceProvider.GetRequiredService<IStorage>();
        storage.Set("preview", "12", DateTimeOffset.UtcNow.AddMinutes(1));
        var controller = new CaptchaController(scope.ServiceProvider.GetRequiredService<ICaptcha>());
        var result = Assert.IsType<FileContentResult>(controller.DynamicCaptcha("preview", "PERSIAN", fontName));
        Assert.Equal("image/jpeg", result.ContentType);
        Assert.Equal("12", storage.Get("preview"));
        Assert.IsType<BadRequestObjectResult>(controller.Captcha(new string('a', 129)));
    }

    private static ServiceProvider CreateProvider()
    {
        var services = new ServiceCollection();
        services.AddCaptcha();
        return services.BuildServiceProvider();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Base64EndpointReturnsOnlyTheImageAndAServerGeneratedId(bool animation)
    {
        var services = new ServiceCollection();
        services.AddCaptcha(options => options.ImageOption.Animation = animation);
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var controller = new CaptchaController(scope.ServiceProvider.GetRequiredService<ICaptcha>());
        var response = Assert.IsType<OkObjectResult>(controller.Base64());
        var json = JsonSerializer.SerializeToElement(response.Value);
        Assert.Equal(new[] { "contentType", "id", "imageBase64" },
            json.EnumerateObject().Select(p => p.Name).OrderBy(name => name).ToArray());
        var id = json.GetProperty("id").GetString()!;
        Assert.True(Guid.TryParseExact(id, "N", out _));
        Assert.False(string.IsNullOrEmpty(scope.ServiceProvider.GetRequiredService<IStorage>().Get(id)));
        using var data = SKData.CreateCopy(Convert.FromBase64String(json.GetProperty("imageBase64").GetString()!));
        using var codec = SKCodec.Create(data);
        Assert.NotNull(codec);
        Assert.Equal(animation ? SKEncodedImageFormat.Gif : SKEncodedImageFormat.Jpeg, codec.EncodedFormat);
        Assert.Equal(animation ? "image/gif" : "image/jpeg", json.GetProperty("contentType").GetString());
        var next = JsonSerializer.SerializeToElement(Assert.IsType<OkObjectResult>(controller.Base64()).Value);
        Assert.NotEqual(id, next.GetProperty("id").GetString());
    }

    [Theory]
    [InlineData(CaptchaType.PERSIAN, 0)]
    [InlineData(CaptchaType.NUMBER_FA, 33)]
    [InlineData(CaptchaType.ARITHMETIC_FA, 1)]
    [InlineData(CaptchaType.ARITHMETIC_FA, 6)]
    public void InvalidLengthsAreRejected(CaptchaType type, int length) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new DefaultCaptchaCodeGenerator(type).Generate(length));

    [Fact]
    public void InvalidTypeIsRejected() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new DefaultCaptchaCodeGenerator((CaptchaType)999));

    [Fact]
    public void InvalidImageSizeIsRejected() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new DefaultCaptchaImageGenerator()
            .Generate("۱۲", new CaptchaImageGeneratorOption { Width = 0 }));

    [Fact]
    public void AnimatedSingleCharacterRemainsVisibleAndLinesDoNotRequireBubbles()
    {
        var renderer = new InspectingRenderer();
        var bytes = renderer.Generate("آ", new CaptchaImageGeneratorOption
        {
            Animation = true, BubbleCount = 0, InterferenceLineCount = 2
        });
        Assert.Equal(2, renderer.LineCount);
        Assert.Equal(1f, renderer.TextAlpha);
        using var bitmap = SKBitmap.Decode(bytes);
        Assert.NotNull(bitmap);
    }

    [Fact]
    public void PersianLettersRenderRightToLeftWhileNumbersKeepTheirOrder()
    {
        var renderer = new InspectingRenderer();
        Assert.Equal(new[] { "پ", "ب", "ا" }, renderer.TextOrder("ابپ"));
        Assert.Equal(new[] { "۱", "۲", "۳" }, renderer.TextOrder("۱۲۳"));
    }

    private sealed class InspectingRenderer : DefaultCaptchaImageGenerator
    {
        public int LineCount { get; private set; }
        public float TextAlpha { get; private set; }
        public string[] TextOrder(string text) => GenerateTextGraphicDescriptions(150, 48, text,
            DefaultFontFamilys.Instance.Vazirmatn, 26, DefaultColors.Instance.Colors, false)
            .Select(description => description.Text).ToArray();

        protected override void DrawInterferenceLines(SKCanvas canvas, List<InterferenceLineGraphicDescription> descriptions)
        {
            LineCount = descriptions.Count;
            base.DrawInterferenceLines(canvas, descriptions);
        }

        protected override void DrawTexts(SKCanvas canvas, List<TextGraphicDescription> descriptions)
        {
            TextAlpha = descriptions[0].BlendPercentage;
            base.DrawTexts(canvas, descriptions);
        }
    }
}
