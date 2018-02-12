using EW.Duenna.Map;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.Duenna.Properties;

namespace EW.Duenna
{
    class ImageBuilder
    {
        private const int IMAGE_WIDTH = 500;
        private const int IMAGE_HEIGHT = 450;
        private const int TOP_HEADER_SECTION_1 = 255;
        private const int TOP_HEADER_SECTION_2 = 339;
        private const int LEFT_TEXT_HEADINGS = 8;
        private const int LEFT_TEXT_SUBHEADINGS = 16;
        private const int LEFT_TEXT_VALUES = 100;
        private const int RIGHT_TEXT_HEADINGS = 258;
        private const int RIGHT_TEXT_SUBHEADINGS = 266;
        private const int RIGHT_TEXT_VALUES = 350;

        private readonly Brush background = Brushes.White;
        private readonly Brush foreground = Brushes.Black;
        private readonly Brush textFailed = Brushes.Red;
        private readonly Brush textCaution = new SolidBrush(Color.FromArgb(245, 197, 44));
        private readonly Brush textValid = Brushes.Green;
        private readonly Brush borderFailed = Brushes.Red;
        private readonly Brush borderCaution = Brushes.Yellow;
        private readonly Brush borderValid = new SolidBrush(Color.FromArgb(0, 255, 0));

        private readonly Font copyFont = new Font("Arial", 9, FontStyle.Regular, GraphicsUnit.Pixel);
        private readonly Font headerFont = new Font("Arial", 11, FontStyle.Bold, GraphicsUnit.Pixel);
        private readonly Font valueFont = new Font("Microsoft Sans Serif", 11, FontStyle.Regular, GraphicsUnit.Pixel);
        private readonly Font resultFont = new Font("Microsoft Sans Serif", 11, FontStyle.Bold, GraphicsUnit.Pixel);
        private readonly Font fsVersionFont = new Font("Arial", 14, FontStyle.Regular, GraphicsUnit.Pixel);
        private readonly Font watermarkFont = new Font("Arial", 32, FontStyle.Bold, GraphicsUnit.Pixel);

        private readonly Bitmap bitmap;
        private readonly Graphics graphics;

        private readonly IMapBuilder mapBuilder;

        public ImageBuilder(IMapBuilder map)
        {
            mapBuilder = map;

            bitmap = new Bitmap(Resources.BlankDuenna);
            graphics = Graphics.FromImage(bitmap);

        }

        public Image Build(Baton batonData)
        {
            return bitmap;
        }
      
    }
}
