using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Shapes;

using GinRummy.Client.Converters;
using GinRummy.Client.ViewModels;

namespace GinRummy.Client.Controls
{
    // The avatars of other players live in data templates, which cannot reach the cache of pictures by themselves.
    // The shape is painted with the picture, so the round outline of the avatar needs no clip of its own.
    public static class AvatarPictureCommon
    {
        public static readonly DependencyProperty PublicTagProperty =
            DependencyProperty.RegisterAttached(
                "PublicTag",
                typeof(int?),
                typeof(AvatarPictureCommon),
                new PropertyMetadata(null, HandlePublicTagChanged));

        private static readonly PictureSourceConverter s_pictureSourceConverter = new PictureSourceConverter();

        // WPF resolves an attached property from XAML through static Get and Set accessors, so these cannot be a property.
        public static int? GetPublicTag(DependencyObject element)
        {
            return (int?)element.GetValue(PublicTagProperty);
        }

        public static void SetPublicTag(DependencyObject element, int? value)
        {
            element.SetValue(PublicTagProperty, value);
        }

        // The designer runs without the client, so there the shape stays empty and the default avatar behind it shows.
        // A guest has no tag and no picture, so its shape stays empty too.
        private static void HandlePublicTagChanged(DependencyObject element, DependencyPropertyChangedEventArgs e)
        {
            Shape avatar = (Shape)element;
            App client = Application.Current as App;
            int? publicTag = (int?)e.NewValue;
            ImageBrush picture = null;
            if ((client != null) && publicTag.HasValue)
            {
                Binding pictureBinding = new Binding(nameof(PlayerPictureViewModel.Picture));
                pictureBinding.Source = client.ProfilePictures.Find(publicTag.Value);
                pictureBinding.Converter = s_pictureSourceConverter;
                picture = new ImageBrush();
                picture.Stretch = Stretch.UniformToFill;
                BindingOperations.SetBinding(picture, ImageBrush.ImageSourceProperty, pictureBinding);
            }

            avatar.Fill = picture;
        }
    }
}
