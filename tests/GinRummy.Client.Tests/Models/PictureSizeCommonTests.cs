using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

using GinRummy.Client.Models;
using NUnit.Framework;

namespace GinRummy.Client.Tests.Models
{
    [TestFixture]
    public class PictureSizeCommonTests
    {
        private const int WideWidth = 600;
        private const int WideHeight = 300;
        private const int ShrunkHeight = 128;
        private const int SmallSide = 100;
        private const int BytesPerPixel = 4;
        private const double ScreenDpi = 96;

        [Test]
        public void Test_ShrinkToAvatar_WidePicture_FitsTheLongestSideInTheAvatarSize()
        {
            byte[] picture = CreatePng(WideWidth, WideHeight);

            BitmapFrame shrunkFrame = Decode(PictureSizeCommon.ShrinkToAvatar(picture));

            CollectionAssert.AreEqual(
                new[] { PictureSizeCommon.MaxSide, ShrunkHeight },
                new[] { shrunkFrame.PixelWidth, shrunkFrame.PixelHeight });
        }

        [Test]
        public void Test_ShrinkToAvatar_SmallPicture_KeepsItsOwnBytes()
        {
            byte[] picture = CreatePng(SmallSide, SmallSide);

            byte[] shrunkPicture = PictureSizeCommon.ShrinkToAvatar(picture);

            Assert.AreSame(picture, shrunkPicture);
        }

        [Test]
        public void Test_ShrinkToAvatar_BytesThatAreNoPicture_ReturnsAnEmptyPicture()
        {
            byte[] picture = { 1, 2, 3, 4 };

            byte[] shrunkPicture = PictureSizeCommon.ShrinkToAvatar(picture);

            CollectionAssert.IsEmpty(shrunkPicture);
        }

        private static byte[] CreatePng(int width, int height)
        {
            int stride = width * BytesPerPixel;
            BitmapSource bitmap = BitmapSource.Create(
                width,
                height,
                ScreenDpi,
                ScreenDpi,
                PixelFormats.Bgra32,
                null,
                new byte[stride * height],
                stride);
            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmap));
            using (MemoryStream pictureStream = new MemoryStream())
            {
                encoder.Save(pictureStream);

                return pictureStream.ToArray();
            }
        }

        private static BitmapFrame Decode(byte[] picture)
        {
            using (MemoryStream pictureStream = new MemoryStream(picture))
            {
                return BitmapFrame.Create(pictureStream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
            }
        }
    }
}
