using System;
using System.Collections.Generic;
using System.Globalization;
using SkiaSharp;

namespace System.Drawing
{
    [Flags] public enum FontStyle { Regular = 0, Bold = 1, Italic = 2 }
    public enum StringAlignment { Near, Center, Far }
    public enum StringTrimming { None, Character, Word }
    [Flags] public enum StringFormatFlags { NoWrap = 0x1000, NoClip = 0x4000 }

    public sealed class StringFormat : IDisposable
    {
        public StringAlignment Alignment { get; set; }
        public StringAlignment LineAlignment { get; set; }
        public StringTrimming Trimming { get; set; }
        public StringFormatFlags FormatFlags { get; set; }
        public void Dispose() { }
    }

    public sealed class Font : IDisposable
    {
        public Font(string familyName, float size, FontStyle style = FontStyle.Regular, GraphicsUnit unit = GraphicsUnit.Point)
        {
            if (size <= 0 || !float.IsFinite(size)) throw new ArgumentOutOfRangeException(nameof(size));
            FontStyle = style;
            Size = unit switch
            {
                GraphicsUnit.Point => size * 96 / 72,
                GraphicsUnit.Inch => size * 96,
                GraphicsUnit.Millimeter => size * 96 / 25.4f,
                _ => size
            };
            var weight = (style & FontStyle.Bold) != 0 ? SKFontStyleWeight.Bold : SKFontStyleWeight.Normal;
            var slant = (style & FontStyle.Italic) != 0 ? SKFontStyleSlant.Italic : SKFontStyleSlant.Upright;
            using var skStyle = new SKFontStyle(weight, SKFontStyleWidth.Normal, slant);
            string family = familyName;
            if (OperatingSystem.IsMacOS())
            {
                family = familyName switch
                {
                    "Microsoft YaHei" or "Microsoft YaHei UI" => "PingFang SC",
                    "Segoe UI Symbol" => "Apple Symbols",
                    "Comic Sans MS" => "Chalkboard",
                    _ => familyName
                };
            }
            Typeface = SKTypeface.FromFamilyName(family, skStyle) ?? SKTypeface.Default;
        }

        public float Size { get; }
        public FontStyle FontStyle { get; }
        internal SKTypeface Typeface { get; }

        internal SKTypeface MatchTypeface(int codePoint)
        {
            var weight = (FontStyle & FontStyle.Bold) != 0 ? SKFontStyleWeight.Bold : SKFontStyleWeight.Normal;
            var slant = (FontStyle & FontStyle.Italic) != 0 ? SKFontStyleSlant.Italic : SKFontStyleSlant.Upright;
            using var style = new SKFontStyle(weight, SKFontStyleWidth.Normal, slant);
            return SKFontManager.Default.MatchCharacter(Typeface.FamilyName, style, new[] { "zh-Hans" }, codePoint);
        }

        public void Dispose()
        {
            if (Typeface != SKTypeface.Default) Typeface.Dispose();
        }
    }

    internal sealed class TextLayout : IDisposable
    {
        internal readonly record struct Run(string Text, SKTypeface Typeface, float Width);
        internal readonly record struct Line(List<Run> Runs, float Width);

        private readonly Font font;
        private readonly Dictionary<int, SKTypeface> fallbacks = new Dictionary<int, SKTypeface>();
        private readonly List<SKTypeface> ownedTypefaces = new List<SKTypeface>();
        public List<Line> Lines { get; } = new List<Line>();
        public float Width { get; private set; }
        public float Height => Lines.Count * LineHeight;
        public float LineHeight { get; }
        public float Baseline { get; }

        public TextLayout(string text, Font font, SKPaint paint, float maxWidth, StringFormat format)
        {
            this.font = font;
            paint.Typeface = font.Typeface;
            SKFontMetrics metrics = paint.FontMetrics;
            LineHeight = metrics.Descent - metrics.Ascent + MathF.Max(0, metrics.Leading);
            Baseline = -metrics.Ascent;
            bool wrap = maxWidth > 0 && float.IsFinite(maxWidth) && (format.FormatFlags & StringFormatFlags.NoWrap) == 0;
            foreach (string paragraph in text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
            {
                if (!wrap) AddLine(paragraph, paint);
                else Wrap(paragraph, maxWidth, paint);
            }
        }

        private void Wrap(string paragraph, float maxWidth, SKPaint paint)
        {
            if (paragraph.Length == 0)
            {
                AddLine(paragraph, paint);
                return;
            }

            int[] offsets = StringInfo.ParseCombiningCharacters(paragraph);
            int start = 0;
            while (start < offsets.Length)
            {
                int naturalBreak = -1;
                float width = 0;
                int end = start;
                while (end < offsets.Length)
                {
                    int last = end + 1 < offsets.Length ? offsets[end + 1] : paragraph.Length;
                    string element = paragraph[offsets[end]..last];
                    paint.Typeface = TypefaceFor(element, paint);
                    float measured = paint.MeasureText(element);
                    if (end > start && width + measured > maxWidth) break;
                    width += measured;
                    end++;
                    if (char.IsWhiteSpace(element, 0) || element[0] >= '\u3000') naturalBreak = end;
                }

                if (end < offsets.Length && naturalBreak > start) end = naturalBreak;
                int lastOffset = end < offsets.Length ? offsets[end] : paragraph.Length;
                AddLine(paragraph[offsets[start]..lastOffset].TrimEnd(), paint);
                start = end;
                while (start < offsets.Length && char.IsWhiteSpace(paragraph, offsets[start])) start++;
            }
        }

        private void AddLine(string text, SKPaint paint)
        {
            var runs = new List<Run>();
            float width = 0;
            int start = 0;
            SKTypeface current = font.Typeface;
            var elements = StringInfo.GetTextElementEnumerator(text);
            while (elements.MoveNext())
            {
                SKTypeface typeface = TypefaceFor(elements.GetTextElement(), paint);
                if (typeface == current) continue;
                int end = elements.ElementIndex;
                if (end > start) width += AddRun(runs, text[start..end], current, paint);
                start = end;
                current = typeface;
            }
            if (start < text.Length) width += AddRun(runs, text[start..], current, paint);
            Lines.Add(new Line(runs, width));
            Width = MathF.Max(Width, width);
        }

        private static float AddRun(List<Run> runs, string text, SKTypeface typeface, SKPaint paint)
        {
            paint.Typeface = typeface;
            float width = paint.MeasureText(text);
            runs.Add(new Run(text, typeface, width));
            return width;
        }

        private SKTypeface TypefaceFor(string element, SKPaint paint)
        {
            paint.Typeface = font.Typeface;
            if (paint.ContainsGlyphs(element)) return font.Typeface;
            int codePoint = char.IsSurrogatePair(element, 0) ? char.ConvertToUtf32(element, 0) : element[0];
            if (fallbacks.TryGetValue(codePoint, out SKTypeface found)) return found;
            found = font.MatchTypeface(codePoint);
            if (found != null && found != SKTypeface.Default && found != font.Typeface && !ownedTypefaces.Contains(found))
                ownedTypefaces.Add(found);
            return fallbacks[codePoint] = found ?? font.Typeface;
        }

        public void Dispose()
        {
            foreach (SKTypeface typeface in ownedTypefaces) typeface.Dispose();
        }
    }
}

namespace System.Drawing.Text
{
    public enum TextRenderingHint { SystemDefault, SingleBitPerPixelGridFit, SingleBitPerPixel, AntiAliasGridFit, AntiAlias, ClearTypeGridFit }
}
