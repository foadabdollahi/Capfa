using Capfa.Generator.Image.Gif;
using Capfa.Generator.Image.Models;
using Capfa.Generator.Image.Option;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Capfa.Generator.Image
{
    /// <summary>
    /// تولیدکننده تصویر کپچا
    /// </summary>
    public class DefaultCaptchaImageGenerator : ICaptchaImageGenerator
    {
        private static readonly Random Random = System.Random.Shared;

        /// <summary>
        /// رنگ تصادفی
        /// </summary>
        /// <param name="colors">رنگ‌های مبنا</param>
        /// <returns></returns>
        private SKColor RandomColor(IEnumerable<SKColor> colors)
        {
            var index = Random.Next(colors.Count());
            return colors.ElementAt(index);
        }

        /// <summary>
        /// رنگ تصادفی
        /// </summary>
        /// <param name="colors">رنگ‌های مبنا</param>
        /// <param name="count">تعداد انتخاب تصادفی</param>
        /// <returns></returns>
        private List<SKColor> RandomColor(IEnumerable<SKColor> colors, int count)
        {
            var result = new List<SKColor>();

            if (colors.Count() < count)
            {
                // انتخاب با تکرار
                for (var i = 0; i < count; i++)
                {
                    result.Add(RandomColor(colors));
                }
            }
            else
            {
                // انتخاب بدون تکرار
                var pickIndexs = Enumerable.Range(0, colors.Count()).ToList();
                for (var i = 0; i < count; i++)
                {
                    var selectedIndex = Random.Next(pickIndexs.Count());
                    result.Add(colors.ElementAt(pickIndexs[selectedIndex]));
                    pickIndexs.RemoveAt(selectedIndex);
                }
            }

            return result;
        }

        /// <summary>
        /// ساخت مشخصات حباب‌ها
        /// </summary>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <param name="count"></param>
        /// <param name="minRadius"></param>
        /// <param name="maxRadius"></param>
        /// <param name="thickness"></param>
        /// <returns></returns>
        protected virtual List<BubbleGraphicDescription> GenerateBubbleGraphicDescriptions(int width, int height, int count, int minRadius, int maxRadius, float thickness, IEnumerable<SKColor> foregroundColors)
        {
            var result = new List<BubbleGraphicDescription>();

            for (var i = 0; i < count; i++)
            {
                var radius = Random.Next(minRadius, maxRadius + 1);
                var cx = Random.Next(width - 25) + radius;
                var cy = Random.Next(height - 15) + radius;
                result.Add(new BubbleGraphicDescription
                {
                    Cx = cx,
                    Cy = cy,
                    Radius = radius,
                    Thickness = thickness,
                    Color = RandomColor(foregroundColors)
                });
            }

            return result;
        }

        /// <summary>
        /// رسم حباب‌ها
        /// </summary>
        /// <param name="canvas">canvas</param>
        /// <param name="bubbleGraphicDescriptions">مشخصات حباب</param>
        protected virtual void DrawBubbles(SKCanvas canvas, List<BubbleGraphicDescription> graphicDescriptions)
        {
            graphicDescriptions.ForEach(gd =>
            {
                using (var paint = new SKPaint())
                {
                    paint.IsAntialias = true;
                    paint.StrokeWidth = gd.Thickness;
                    paint.Style = SKPaintStyle.Stroke;
                    paint.Color = gd.Color.WithAlpha((byte)(255 * gd.BlendPercentage));
                    canvas.DrawCircle(gd.Cx, gd.Cy, gd.Radius, paint);
                }
            });
        }

        /// <summary>
        /// رسم حباب‌ها
        /// </summary>
        /// <param name="canvas">canvas</param>
        /// <param name="option">تنظیمات</param>
        protected virtual void DrawBubbles(SKCanvas canvas, CaptchaImageGeneratorOption option)
        {
            var graphicDescriptions = GenerateBubbleGraphicDescriptions(option.Width, option.Height, option.BubbleCount, option.BubbleMinRadius, option.BubbleMaxRadius, option.BubbleThickness, option.ForegroundColors);
            DrawBubbles(canvas, graphicDescriptions);
        }

        /// <summary>
        /// ساخت مشخصات خطوط مزاحم
        /// </summary>
        /// <param name="width">عرض</param>
        /// <param name="height">ارتفاع</param>
        /// <param name="count">تعداد</param>
        /// <returns>مشخصات خطوط مزاحم</returns>
        protected virtual List<InterferenceLineGraphicDescription> GenerateInterferenceLineGraphicDescriptions(int width, int height, int count, IEnumerable<SKColor> foregroundColors)
        {
            var result = new List<InterferenceLineGraphicDescription>();

            for (var i = 0; i < count; i++)
            {
                bool leftInBottom = Random.Next(2) == 0;
                int x1 = 5, y1 = leftInBottom ? Random.Next(height / 2, height - 5) : Random.Next(5, height / 2);
                int x2 = width - 5, y2 = leftInBottom ? Random.Next(5, height / 2) : Random.Next(height / 2, height - 5);
                int ctrlx1 = Random.Next(width / 4, width / 4 * 3), ctrly1 = Random.Next(5, height - 5);
                int ctrlx2 = Random.Next(width / 4, width / 4 * 3), ctrly2 = Random.Next(5, height - 5);
                result.Add(new InterferenceLineGraphicDescription
                {
                    Color = RandomColor(foregroundColors),
                    Start = new SKPoint(x1, y1),
                    Ctrl1 = new SKPoint(ctrlx1, ctrly1),
                    Ctrl2 = new SKPoint(ctrlx2, ctrly2),
                    End = new SKPoint(x2, y2)
                });
            }

            return result;
        }

        /// <summary>
        /// رسم خطوط مزاحم
        /// </summary>
        /// <param name="canvas">canvas</param>
        /// <param name="width">عرض کپچا</param>
        /// <param name="height">ارتفاع کپچا</param>
        protected virtual void DrawInterferenceLines(SKCanvas canvas, List<InterferenceLineGraphicDescription> graphicDescriptions)
        {
            graphicDescriptions.ForEach(gd =>
            {
                using (var paint = new SKPaint())
                {
                    paint.IsAntialias = true;
                    paint.StrokeWidth = 1;
                    paint.Style = SKPaintStyle.Stroke;
                    paint.Color = gd.Color.WithAlpha((byte)(255 * gd.BlendPercentage));

                    using (SKPath path = new SKPath())
                    {
                        path.MoveTo(gd.Start);
                        path.CubicTo(gd.Ctrl1, gd.Ctrl2, gd.End);
                        canvas.DrawPath(path, paint);
                    }
                }
            });
        }

        /// <summary>
        /// رسم خطوط مزاحم
        /// </summary>
        /// <param name="canvas">canvas</param>
        /// <param name="width">option</param>
        protected virtual void DrawInterferenceLines(SKCanvas canvas, CaptchaImageGeneratorOption option)
        {
            var graphicDescriptions = GenerateInterferenceLineGraphicDescriptions(option.Width, option.Height, option.InterferenceLineCount, option.ForegroundColors);
            DrawInterferenceLines(canvas, graphicDescriptions);
        }

        /// <summary>
        /// ساخت مشخصات خطوط مزاحم
        /// </summary>
        /// <param name="width">عرض</param>
        /// <param name="height">ارتفاع</param>
        /// <param name="text">متن</param>
        /// <param name="font">فونت</param>
        /// <param name="fontSize">اندازه فونت</param>
        /// <param name="textBold">نمایش ضخیم متن</param>
        /// <returns>مشخصات متن</returns>
        protected virtual List<TextGraphicDescription> GenerateTextGraphicDescriptions(int width, int height, string text, SKTypeface font, float fontSize, IEnumerable<SKColor> foregroundColors, bool textBold)
        {
            var result = new List<TextGraphicDescription>();
            // حروف مستقل کپچا از راست به چپ خوانده می‌شوند؛ ترتیب عبارت ریاضی حفظ می‌شود.
            if (text.Any(c => c >= 'آ' && c <= 'ی' && char.IsLetter(c)))
                text = new string(text.Reverse().ToArray());
            var textPositions = MeasureTextPositions(width, height, text, font, fontSize);
            var colors = RandomColor(foregroundColors, text.Count());

            for (var i = 0; i < text.Count(); i++)
            {
                result.Add(new TextGraphicDescription
                {
                    Text = text[i].ToString(),
                    Font = font,
                    Color = colors[i],
                    Location = textPositions[i],
                    FontSize = fontSize,
                    TextBold = textBold
                });
            }

            return result;
        }

        /// <summary>
        /// رسم خطوط مزاحم
        /// </summary>
        /// <param name="ctx">زمینه</param>
        /// <param name="graphicDescriptions">مشخصات گرافیکی</param>
        protected virtual void DrawTexts(SKCanvas canvas, List<TextGraphicDescription> graphicDescriptions)
        {
            graphicDescriptions.ForEach(gd =>
            {
                using (var paint = new SKPaint())
                {
                    paint.StrokeWidth = 1;
                    using var font = new SKFont(gd.Font, gd.FontSize) { Embolden = gd.TextBold };
                    paint.IsAntialias = true;

                    paint.Color = gd.Color.WithAlpha((byte)(255 * gd.BlendPercentage));

                    canvas.DrawText(gd.Text, gd.Location.X, gd.Location.Y, font, paint);
                }
            });
        }

        /// <summary>
        /// رسم متن
        /// </summary>
        /// <param name="ctx">زمینه</param>
        /// <param name="text"></param>
        /// <param name="option"></param>
        protected virtual void DrawTexts(SKCanvas canvas, string text, CaptchaImageGeneratorOption option)
        {
            var graphicDescriptions = GenerateTextGraphicDescriptions(option.Width, option.Height, text, option.FontFamily, option.FontSize, option.ForegroundColors, option.TextBold);
            DrawTexts(canvas, graphicDescriptions);
        }

        /// <summary>
        /// محاسبه موقعیت متن
        /// </summary>
        /// <param name="width">عرض کپچا</param>
        /// <param name="height">ارتفاع کپچا</param>
        /// <param name="text">متن موردنظر برای رسم</param>
        /// <param name="paint">قلم</param>
        /// <returns>بازگرداندن موقعیت هر حرف</returns>
        public virtual List<PointF> MeasureTextPositions(int width, int height, string text, SKTypeface font, float fontSize)
        {
            using (var skFont = new SKFont(font, fontSize))
            {
                var result = new List<PointF>();
                if (string.IsNullOrWhiteSpace(text)) return result;

                // محاسبه عرض حروف
                var charWidths = new List<float>();
                foreach (var s in text)
                {
                    var charWidth = skFont.MeasureText(s.ToString());
                    charWidths.Add(charWidth);
                }

                // محاسبه مختصات افقی حروف
                var currentX = 0.0f;
                var charTotalWidth = charWidths.Sum(x => x);

                // محاسبه ارتفاع متن
                SKRect textBounds = new SKRect();
                skFont.MeasureText(text, out textBounds);
                var fontHeight = (int)textBounds.Height;

                for (var i = 0; i < text.Count(); i++)
                {
                    // عرض هر خانه متناسب با عرض حرف محاسبه می‌شود
                    var wrapperWidth = charWidths[i] * 1.0f / charTotalWidth * width;
                    // فاصله افقی حرف در خانه
                    var padding = (wrapperWidth - charWidths[i]) / 2;
                    var textX = currentX + padding;
                    int textY = (height + fontHeight) / 2;  // مختصات عمودی متن
                    result.Add(new PointF(textX, textY));
                    currentX += wrapperWidth;
                }

                return result;
            }
        }

        /// <summary>
        /// تولید
        /// </summary>
        /// <param name="text"></param>
        /// <param name="option"></param>
        /// <returns></returns>
        public virtual byte[] Generate(string text, CaptchaImageGeneratorOption option)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(text);
            ArgumentNullException.ThrowIfNull(option);
            if (option.Width < 32 || option.Width > 2048 || option.Height < 24 || option.Height > 512 ||
                !float.IsFinite(option.FontSize) || option.FontSize <= 0 || option.FontFamily == null ||
                option.BubbleCount < 0 || option.BubbleCount > 100 ||
                option.InterferenceLineCount < 0 || option.InterferenceLineCount > 100 ||
                option.BubbleMinRadius < 1 || option.BubbleMaxRadius < option.BubbleMinRadius ||
                option.BubbleMaxRadius > Math.Min(option.Width, option.Height) ||
                option.FrameDelay < 1 || option.Quality < 0 || option.Quality > 100 || text.Length > 32)
                throw new ArgumentOutOfRangeException(nameof(option), "تنظیمات تصویر کپچا معتبر نیست.");
            if (option.ForegroundColors == null || option.ForegroundColors.Count == 0)
                option.ForegroundColors = new List<SKColor>(DefaultColors.Instance.Colors);

            if (option.Animation)
            {
                return GenerateAnimation(text, option);
            }
            else
            {
                return GenerateNormal(text, option);
            }
        }

        private byte[] GenerateNormal(string text, CaptchaImageGeneratorOption option)
        {
            using (var bitmap = new SKBitmap(option.Width, option.Height, false))
            {
                using (var canvas = new SKCanvas(bitmap))
                {
                    // رسم پس‌زمینه
                    canvas.DrawColor(option.BackgroundColor);
                    // رسم حباب‌ها
                    DrawBubbles(canvas, option);
                    // رسم خطوط مزاحم
                    DrawInterferenceLines(canvas, option);
                    // رسم حروف
                    DrawTexts(canvas, text, option);

                    using (SKData p = bitmap.Encode(SKEncodedImageFormat.Jpeg, option.Quality))
                    {
                        return p.ToArray();
                    }
                }
            }
        }

        /// <summary>
        /// محاسبه شفافیت
        /// </summary>
        /// <param name="frameIndex">شماره فریم</param>
        /// <param name="textIndex">شماره حرف</param>
        /// <param name="len">طول کپچا</param>
        /// <returns>شفافیت متن</returns>
        private float GenerateBlendPercentage(int frameIndex, int textIndex, int len)
        {
            int num = frameIndex + textIndex;
            if (len <= 1) return 1;
            float r = (float)1 / (len - 1);
            float s = len * r;
            return num >= len ? (num * r - s) : num * r;
        }

        /// <summary>
        /// تولید تصویر متحرک
        /// </summary>
        /// <param name="text"></param>
        /// <param name="option"></param>
        /// <returns></returns>
        private byte[] GenerateAnimation(string text, CaptchaImageGeneratorOption option)
        {
            var texGraphicDescriptions = GenerateTextGraphicDescriptions(option.Width, option.Height, text, option.FontFamily, option.FontSize, option.ForegroundColors, option.TextBold);
            var bubbleGraphicDescriptions = option.BubbleCount != 0 ?
                GenerateBubbleGraphicDescriptions(option.Width, option.Height, option.BubbleCount, option.BubbleMinRadius, option.BubbleMaxRadius, option.BubbleThickness, option.ForegroundColors)
                :
                new List<BubbleGraphicDescription>();
            var interferenceLineGraphicDescriptions = option.InterferenceLineCount != 0 ?
                GenerateInterferenceLineGraphicDescriptions(option.Width, option.Height, option.InterferenceLineCount, option.ForegroundColors)
                :
                new List<InterferenceLineGraphicDescription>();

            AnimatedGifEncoder gifEncoder = new AnimatedGifEncoder();
            gifEncoder.Start();
            gifEncoder.SetDelay(option.FrameDelay);
            //-1:no repeat,0:always repeat
            gifEncoder.SetRepeat(0);

            for (var i = 0; i < text.Length; i++)
            {
                // تنظیم شفافیت
                for (var j = 0; j < texGraphicDescriptions.Count; j++)
                {
                    texGraphicDescriptions[j].BlendPercentage = GenerateBlendPercentage(i, j, text.Length);
                }
                for (var j = 0; j < interferenceLineGraphicDescriptions.Count; j++)
                {
                    interferenceLineGraphicDescriptions[j].BlendPercentage = 0.7f;
                }
                for (var j = 0; j < bubbleGraphicDescriptions.Count; j++)
                {
                    bubbleGraphicDescriptions[j].BlendPercentage = Random.Next(10) * 0.1f;
                }

                using (var bitmap = new SKBitmap(option.Width, option.Height, false))
                {
                    using (var canvas = new SKCanvas(bitmap))
                    {
                        // رسم پس‌زمینه
                        canvas.DrawColor(option.BackgroundColor);
                        // رسم حباب‌ها
                        DrawBubbles(canvas, bubbleGraphicDescriptions);
                        // رسم خطوط مزاحم
                        DrawInterferenceLines(canvas, interferenceLineGraphicDescriptions);
                        // رسم حروف
                        DrawTexts(canvas, texGraphicDescriptions);

                        using (var image = SKImage.FromBitmap(bitmap))
                        {
                            gifEncoder.AddFrame(image);
                        }
                    }
                }
            }

            gifEncoder.Finish();
            using var stream = gifEncoder.Output();
            return stream.ToArray();
        }
    }
}
