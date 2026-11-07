using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using SkiaSharp;

namespace Capfa
{
    public class DefaultFontFamilys
    {
        public static DefaultFontFamilys Instance = new DefaultFontFamilys();
        private static readonly List<SKTypeface> _fontFamilies = new List<SKTypeface>();
        private static readonly ConcurrentDictionary<string, SKTypeface> _fileFonts = new ConcurrentDictionary<string, SKTypeface>(StringComparer.Ordinal);
        private static readonly Dictionary<string, string> FamilyNameMapper = new Dictionary<string, string>
        {
            { "lalezar", "Lalezar" },
            { "vazirmatn", "Vazirmatn" }
        };

        static DefaultFontFamilys()
        {
            var assembly = Assembly.GetExecutingAssembly();
            foreach (var name in assembly.GetManifestResourceNames().Where(n => n.EndsWith(".ttf", StringComparison.OrdinalIgnoreCase)))
            {
                using var stream = assembly.GetManifestResourceStream(name);
                _fontFamilies.Add(SKTypeface.FromStream(stream)
                    ?? throw new InvalidOperationException("بارگذاری فونت کپچا ناموفق بود."));
            }
            if (_fontFamilies.Count == 0)
                throw new InvalidOperationException("بارگذاری فایل فونت کپچا ناموفق بود");
        }

        /// <summary>
        /// دریافت فونت داخلی با نام؛ نام ناشناخته به وزیرمتن برمی‌گردد. مسیر فایل پذیرفته نمی‌شود.
        /// </summary>
        public SKTypeface GetFontFamily(string name)
        {
            var normalizeName = name?.ToLowerInvariant() ?? "vazirmatn";
            var realName = FamilyNameMapper.TryGetValue(normalizeName, out var mapped) ? mapped : "Vazirmatn";
            // نام برخی فونت‌ها در محیط‌های مختلف پسوند دارد؛ با ابتدای نام تطبیق می‌دهیم
            return _fontFamilies.First(f => f.FamilyName.StartsWith(realName, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// بارگذاری فونت از فایل ttf یا otf. مسیر نسبی نسبت به پوشه برنامه (AppContext.BaseDirectory) خوانده می‌شود.
        /// هر فایل فقط یک بار بارگذاری می‌شود. مسیر را فقط از تنظیمات یا کد خودتان بدهید، نه از ورودی کاربر.
        /// </summary>
        public SKTypeface FromFile(string path)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(path);
            var fullPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, path));
            return _fileFonts.GetOrAdd(fullPath, p => File.Exists(p)
                ? SKTypeface.FromFile(p) ?? throw new InvalidOperationException($"فایل فونت کپچا معتبر نیست: {p}")
                : throw new FileNotFoundException("فایل فونت کپچا پیدا نشد.", p));
        }

        /// <summary>
        /// آیا مقدار تنظیمات به فایل فونت اشاره می‌کند
        /// </summary>
        public static bool IsFontFile(string value) =>
            value.EndsWith(".ttf", StringComparison.OrdinalIgnoreCase) || value.EndsWith(".otf", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// لاله‌زار
        /// </summary>
        public SKTypeface Lalezar => GetFontFamily("Lalezar");

        /// <summary>
        /// وزیرمتن
        /// </summary>
        public SKTypeface Vazirmatn => GetFontFamily("Vazirmatn");
    }
}
