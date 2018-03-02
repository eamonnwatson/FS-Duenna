using Duenna.WPF.Interfaces;
using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.CommandWpf;
using GalaSoft.MvvmLight.Messaging;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Duenna.WPF.ViewModel
{
    public class ReviewViewModel : ViewModelBase
    {
        private ImageSource duennaImage;
        public ImageSource DuennaImage
        {
            get { return duennaImage; }
            set { Set(ref duennaImage, value); }
        }

        public RelayCommand<ICloseable> CloseCommand { get; private set; }

        public ReviewViewModel()
        {
            MessengerInstance.Register<NotificationMessage<Image>>(this, ShowImage);
            CloseCommand = new RelayCommand<ICloseable>(window => window.Close());
        }

        private void ShowImage(NotificationMessage<Image> image)
        {
            DuennaImage = Convert(image.Content);
        }

        private BitmapImage Convert(Image image)
        {
            using (var mem = new MemoryStream())
            {
                image.Save(mem, ImageFormat.Bmp);
                mem.Position = 0;
                var outputImage = new BitmapImage();
                outputImage.BeginInit();
                outputImage.StreamSource = mem;
                outputImage.CacheOption = BitmapCacheOption.OnLoad;
                outputImage.EndInit();

                return outputImage;
            }
        }
        
    }
}
