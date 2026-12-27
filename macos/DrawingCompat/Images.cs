using System;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using SkiaSharp;

namespace System.Drawing
{
    public enum GraphicsUnit { World, Display, Pixel, Point, Inch, Document, Millimeter }

    public abstract class Image : IDisposable
    {
        public abstract SKBitmap Native { get; }
        public int Width => Native.Width;
        public int Height => Native.Height;

        public static Image FromStream(Stream stream)
        {
            ArgumentNullException.ThrowIfNull(stream);
            using var encoded = new MemoryStream();
            stream.CopyTo(encoded);
            using var data = SKData.CreateCopy(encoded.ToArray());
            var codec = SKCodec.Create(data) ?? throw new InvalidDataException("Unsupported or invalid image.");
            try { return new CodecImage(codec); }
            catch { codec.Dispose(); throw; }
        }

        public virtual int GetFrameCount(FrameDimension dimension) => 1;

        public virtual int SelectActiveFrame(FrameDimension dimension, int frameIndex)
        {
            if (frameIndex != 0) throw new ArgumentOutOfRangeException(nameof(frameIndex));
            return frameIndex;
        }

        public virtual PropertyItem GetPropertyItem(int id) => throw new ArgumentException("Image property is unavailable.", nameof(id));

        public void Save(string path, ImageFormat format)
        {
            using var image = SKImage.FromBitmap(Native);
            using var data = image.Encode(format.Native, 100) ?? throw new InvalidOperationException("Image encoding failed.");
            using var output = File.Create(path);
            data.SaveTo(output);
        }

        public abstract void Dispose();

        private sealed class CodecImage : Image
        {
            private readonly SKCodec codec;
            private readonly SKCodecFrameInfo[] frames;
            private int activeFrame = -1;

            public CodecImage(SKCodec codec)
            {
                this.codec = codec;
                frames = codec.FrameInfo ?? Array.Empty<SKCodecFrameInfo>();
                Native = new SKBitmap(codec.Info.Width, codec.Info.Height, SKColorType.Bgra8888, SKAlphaType.Premul);
                try { SelectActiveFrame(FrameDimension.Time, 0); }
                catch { Native.Dispose(); throw; }
            }

            public override SKBitmap Native { get; }
            public override int GetFrameCount(FrameDimension dimension) => Math.Max(1, frames.Length);

            public override int SelectActiveFrame(FrameDimension dimension, int frameIndex)
            {
                if ((uint)frameIndex >= (uint)GetFrameCount(dimension)) throw new ArgumentOutOfRangeException(nameof(frameIndex));
                if (activeFrame == frameIndex) return frameIndex;

                // Skia decodes the dependency chain when no compatible, already decoded frame is available.
                int priorFrame = -1;
                if (frames.Length > 0 && activeFrame >= 0 && activeFrame < frameIndex)
                {
                    int required = frames[frameIndex].RequiredFrame;
                    if (required >= 0 && activeFrame >= required && frames[activeFrame].DisposalMethod != SKCodecAnimationDisposalMethod.RestorePrevious)
                        priorFrame = activeFrame;
                }
                activeFrame = -1;
                var result = codec.GetPixels(Native.Info, Native.GetPixels(), Native.RowBytes, new SKCodecOptions(frameIndex, priorFrame));
                if (result != SKCodecResult.Success) throw new InvalidDataException($"Image frame {frameIndex} could not be decoded ({result}).");
                Native.NotifyPixelsChanged();
                activeFrame = frameIndex;
                return frameIndex;
            }

            public override PropertyItem GetPropertyItem(int id)
            {
                if (id != 0x5100 || frames.Length == 0) return base.GetPropertyItem(id);
                var delays = new byte[frames.Length * sizeof(int)];
                for (int i = 0; i < frames.Length; i++)
                    BitConverter.TryWriteBytes(delays.AsSpan(i * sizeof(int)), frames[i].Duration / 10);
                return new PropertyItem { Id = id, Len = delays.Length, Type = 4, Value = delays };
            }

            public override void Dispose()
            {
                codec.Dispose();
                Native.Dispose();
            }
        }
    }

    public sealed class Bitmap : Image
    {
        private BitmapData activeLock;

        public Bitmap(int width, int height, PixelFormat format = PixelFormat.Format32bppArgb)
        {
            if (width <= 0 || height <= 0) throw new ArgumentException("Bitmap dimensions must be positive.");
            VerifyFormat(format);
            PixelFormat = format;
            Native = new SKBitmap(width, height, SKColorType.Bgra8888, SKAlphaType.Premul);
            if (Native.GetPixels() == IntPtr.Zero)
            {
                Native.Dispose();
                throw new OutOfMemoryException("Bitmap pixels could not be allocated.");
            }
            Native.Erase(SKColors.Transparent);
        }

        public override SKBitmap Native { get; }
        public PixelFormat PixelFormat { get; }

        public Color GetPixel(int x, int y)
        {
            SKColor color = Native.GetPixel(x, y);
            return Color.FromArgb(color.Alpha, color.Red, color.Green, color.Blue);
        }

        private static void VerifyFormat(PixelFormat format)
        {
            if (format != PixelFormat.Format32bppPArgb && format != PixelFormat.Format32bppArgb)
                throw new NotSupportedException($"Unsupported bitmap format {format}.");
        }

        public BitmapData LockBits(Rectangle rectangle, ImageLockMode mode, PixelFormat format)
        {
            if (activeLock != null) throw new InvalidOperationException("The bitmap is already locked.");
            if (rectangle.Width <= 0 || rectangle.Height <= 0 || !new Rectangle(0, 0, Width, Height).Contains(rectangle))
                throw new ArgumentOutOfRangeException(nameof(rectangle));
            if (mode != ImageLockMode.ReadOnly && mode != ImageLockMode.WriteOnly && mode != ImageLockMode.ReadWrite)
                throw new ArgumentOutOfRangeException(nameof(mode));
            VerifyFormat(format);

            int stride = checked(rectangle.Width * 4);
            var locked = new BitmapData { Rectangle = rectangle, Mode = mode, PixelFormat = format, Stride = stride };
            if (format == PixelFormat.Format32bppPArgb && Native.RowBytes == stride)
            {
                locked.Scan0 = PixelAddress(rectangle.X, rectangle.Y);
            }
            else
            {
                locked.Scan0 = Marshal.AllocHGlobal(checked(stride * rectangle.Height));
                locked.OwnsMemory = true;
                try
                {
                    if ((mode & ImageLockMode.ReadOnly) != 0) CopyLockPixels(locked, read: true);
                }
                catch { Marshal.FreeHGlobal(locked.Scan0); throw; }
            }
            activeLock = locked;
            return locked;
        }

        public void UnlockBits(BitmapData locked)
        {
            if (locked == null || locked != activeLock) throw new ArgumentException("The bitmap data did not come from this lock.", nameof(locked));
            try
            {
                if ((locked.Mode & ImageLockMode.WriteOnly) != 0)
                {
                    if (locked.OwnsMemory) CopyLockPixels(locked, read: false);
                    Native.NotifyPixelsChanged();
                }
            }
            finally { ReleaseLock(); }
        }

        private IntPtr PixelAddress(int x, int y) => IntPtr.Add(Native.GetPixels(), checked(y * Native.RowBytes + x * 4));

        private void CopyLockPixels(BitmapData locked, bool read)
        {
            var row = new byte[locked.Stride];
            bool convert = locked.PixelFormat == PixelFormat.Format32bppArgb;
            for (int y = 0; y < locked.Height; y++)
            {
                IntPtr bitmapRow = PixelAddress(locked.Rectangle.X, locked.Rectangle.Y + y);
                IntPtr lockedRow = IntPtr.Add(locked.Scan0, y * locked.Stride);
                Marshal.Copy(read ? bitmapRow : lockedRow, row, 0, row.Length);
                if (convert)
                {
                    for (int x = 0; x < row.Length; x += 4)
                    {
                        int alpha = row[x + 3];
                        for (int c = x; c < x + 3; c++)
                            row[c] = read
                                ? (byte)(alpha == 0 ? 0 : Math.Min(255, (row[c] * 255 + alpha / 2) / alpha))
                                : (byte)((row[c] * alpha + 127) / 255);
                    }
                }
                Marshal.Copy(row, 0, read ? lockedRow : bitmapRow, row.Length);
            }
        }

        private void ReleaseLock()
        {
            if (activeLock == null) return;
            if (activeLock.OwnsMemory) Marshal.FreeHGlobal(activeLock.Scan0);
            activeLock.Scan0 = IntPtr.Zero;
            activeLock = null;
        }

        public override void Dispose()
        {
            ReleaseLock();
            Native.Dispose();
        }
    }
}

namespace System.Drawing.Imaging
{
    public enum PixelFormat { Format32bppArgb = 0x26200A, Format32bppPArgb = 0xE200B }
    [Flags] public enum ImageLockMode { ReadOnly = 1, WriteOnly = 2, ReadWrite = 3 }

    public sealed class BitmapData
    {
        internal bool OwnsMemory;
        internal ImageLockMode Mode;
        internal Rectangle Rectangle;
        public int Width => Rectangle.Width;
        public int Height => Rectangle.Height;
        public int Stride { get; internal set; }
        public PixelFormat PixelFormat { get; internal set; }
        public IntPtr Scan0 { get; internal set; }
    }

    public sealed class FrameDimension
    {
        private FrameDimension() { }
        public static FrameDimension Time { get; } = new FrameDimension();
    }

    public sealed class PropertyItem
    {
        public int Id { get; set; }
        public int Len { get; set; }
        public short Type { get; set; }
        public byte[] Value { get; set; }
    }

    public sealed class ImageFormat
    {
        private ImageFormat(SKEncodedImageFormat format) { Native = format; }
        internal SKEncodedImageFormat Native { get; }
        public static ImageFormat Png { get; } = new ImageFormat(SKEncodedImageFormat.Png);
    }

    public sealed class ColorMatrix
    {
        private readonly float[,] entries = new float[5, 5];
        public ColorMatrix()
        {
            for (int i = 0; i < 5; i++) entries[i, i] = 1;
        }
        public ColorMatrix(float[][] values)
        {
            for (int row = 0; row < 5; row++)
                for (int column = 0; column < 5; column++)
                    entries[row, column] = values[row][column];
        }
        public float this[int row, int column]
        {
            get => entries[row, column];
            set => entries[row, column] = value;
        }
        public float Matrix33 { get => entries[3, 3]; set => entries[3, 3] = value; }

        internal SKColorFilter ToFilter()
        {
            var values = new float[20];
            for (int output = 0; output < 4; output++)
            {
                for (int input = 0; input < 4; input++) values[output * 5 + input] = entries[input, output];
                values[output * 5 + 4] = entries[4, output] * 255f;
            }
            return SKColorFilter.CreateColorMatrix(values);
        }
    }

    public sealed class ImageAttributes : IDisposable
    {
        internal SKColorFilter Filter { get; private set; }
        public void SetColorMatrix(ColorMatrix matrix)
        {
            var next = matrix.ToFilter();
            Filter?.Dispose();
            Filter = next;
        }
        public void Dispose()
        {
            Filter?.Dispose();
            Filter = null;
        }
    }
}
