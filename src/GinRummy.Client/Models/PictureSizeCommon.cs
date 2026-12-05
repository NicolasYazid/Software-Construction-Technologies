using System;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace GinRummy.Client.Models
{
    // The avatars are a few dozen units wide, so a bigger picture only adds bytes to every download of it.
    public static class PictureSizeCommon
    {
        public const int MaxSide = 256;

        // A picture already small enough keeps its own bytes, so its format and its quality do not change.
        // A picture that cannot be decoded comes back empty, the same answer the editor gives to an unsupported image.
        public static byte[] ShrinkToAvatar(byte[] picture)
        {
            byte[] shrunkPicture = Array.Empty<byte>();
            try
            {
                using (MemoryStream pictureStream = new MemoryStream(picture))
                {
                    BitmapFrame frame = BitmapFrame.Create(pictureStream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
                    int longestSide = Math.Max(frame.PixelWidth, frame.PixelHeight);
                    shrunkPicture = (longestSide <= MaxSide) ? picture : Encode(Scale(frame, (double)MaxSide / longestSide));
                }
            }
            catch (NotSupportedException)
            {
                // No decoder of this computer reads the picture, so it is refused as unsupported.
            }
            catch (FileFormatException)
            {
                // The picture is damaged, so it is refused as unsupported.
            }

            return shrunkPicture;
        }

        private static BitmapSource Scale(BitmapSource picture, double scale)
        {
            return new TransformedBitmap(picture, new ScaleTransform(scale, scale));
        }

        // PNG keeps the transparency a picture may have, which JPEG would lose.
        private static byte[] Encode(BitmapSource picture)
        {
            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(picture));
            using (MemoryStream encodedStream = new MemoryStream())
            {
                encoder.Save(encodedStream);

                return encodedStream.ToArray();
            }
        }
    }
}
