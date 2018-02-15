using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.Duenna.Interfaces;
using EW.Duenna.Map;
using EW.Duenna.Properties;

namespace EW.Duenna.Builders
{
    sealed class ImageBuilder : IImageBuilder, IExpectImageBuilder
    {
        private Baton baton;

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

        private ImageBuilder(IMapBuilder map, Image watermark)
        {
            mapBuilder = map;

            bitmap = new Bitmap(Resources.BlankDuenna);
            graphics = Graphics.FromImage(bitmap);
            graphics.FillRectangle(background, 0, 0, IMAGE_WIDTH, IMAGE_HEIGHT);
            var watermarkSize = graphics.MeasureString("© FS-Duenna", watermarkFont);
            graphics.DrawString("© FS-Duenna", watermarkFont, new SolidBrush(Color.FromArgb(35, 0, 0, 0)), ((250 - watermarkSize.Width) / 2) + 250, ((200 - watermarkSize.Height) / 2) + 250);

            AddWatermarkImage(watermark);

            graphics.DrawString("Takeoff", headerFont, foreground, LEFT_TEXT_HEADINGS, TOP_HEADER_SECTION_1);
            graphics.DrawString("Sys-Time UTC:", valueFont, foreground, LEFT_TEXT_SUBHEADINGS, TOP_HEADER_SECTION_1 + (12 * 1));
            graphics.DrawString("FS-Time Local:", valueFont, foreground, LEFT_TEXT_SUBHEADINGS, TOP_HEADER_SECTION_1 + (12 * 2));
            graphics.DrawString("Aircraft Weight:", valueFont, foreground, LEFT_TEXT_SUBHEADINGS, TOP_HEADER_SECTION_1 + (12 * 3));
            graphics.DrawString("Location:", valueFont, foreground, LEFT_TEXT_SUBHEADINGS, TOP_HEADER_SECTION_1 + (12 * 4));
            graphics.DrawString("Airport:", valueFont, foreground, LEFT_TEXT_SUBHEADINGS, TOP_HEADER_SECTION_1 + (12 * 5));

            graphics.DrawString("Landing", headerFont, foreground, LEFT_TEXT_HEADINGS, TOP_HEADER_SECTION_2);
            graphics.DrawString("Sys-Time UTC:", valueFont, foreground, LEFT_TEXT_SUBHEADINGS, TOP_HEADER_SECTION_2 + (12 * 1));
            graphics.DrawString("FS-Time Local:", valueFont, foreground, LEFT_TEXT_SUBHEADINGS, TOP_HEADER_SECTION_2 + (12 * 2));
            graphics.DrawString("Aircraft Weight:", valueFont, foreground, LEFT_TEXT_SUBHEADINGS, TOP_HEADER_SECTION_2 + (12 * 3));
            graphics.DrawString("Location:", valueFont, foreground, LEFT_TEXT_SUBHEADINGS, TOP_HEADER_SECTION_2 + (12 * 4));
            graphics.DrawString("Airport:", valueFont, foreground, LEFT_TEXT_SUBHEADINGS, TOP_HEADER_SECTION_2 + (12 * 5));

            graphics.DrawString("En-Route", headerFont, foreground, RIGHT_TEXT_HEADINGS, TOP_HEADER_SECTION_1);
            graphics.DrawString("Aircraft:", valueFont, foreground, RIGHT_TEXT_SUBHEADINGS, TOP_HEADER_SECTION_1 + (12 * 1));
            graphics.DrawString("Max/Avg GS:", valueFont, foreground, RIGHT_TEXT_SUBHEADINGS, TOP_HEADER_SECTION_1 + (12 * 2));
            graphics.DrawString("Max/Avg IAS:", valueFont, foreground, RIGHT_TEXT_SUBHEADINGS, TOP_HEADER_SECTION_1 + (12 * 3));
            graphics.DrawString("Max/Avg Alt:", valueFont, foreground, RIGHT_TEXT_SUBHEADINGS, TOP_HEADER_SECTION_1 + (12 * 4));
            graphics.DrawString("Avg H/T Wind:", valueFont, foreground, RIGHT_TEXT_SUBHEADINGS, TOP_HEADER_SECTION_1 + (12 * 5));

            graphics.DrawString("Summary", headerFont, foreground, RIGHT_TEXT_HEADINGS, TOP_HEADER_SECTION_2);
            graphics.DrawString("Direct Distance:", valueFont, foreground, RIGHT_TEXT_SUBHEADINGS, TOP_HEADER_SECTION_2 + (12 * 1));
            graphics.DrawString("Flight Time:", valueFont, foreground, RIGHT_TEXT_SUBHEADINGS, TOP_HEADER_SECTION_2 + (12 * 2));
            graphics.DrawString("Baton Time:", valueFont, foreground, RIGHT_TEXT_SUBHEADINGS, TOP_HEADER_SECTION_2 + (12 * 3));
            graphics.DrawString("Flight Result:", valueFont, foreground, RIGHT_TEXT_SUBHEADINGS, TOP_HEADER_SECTION_2 + (12 * 4));

            //graphics.DrawString("User:", valueFont, foreground, RIGHT_TEXT_SUBHEADINGS, TOP_TEXT + (12 * 12));
            //graphics.DrawString("Event:", valueFont, foreground, RIGHT_TEXT_SUBHEADINGS, TOP_TEXT + (12 * 13));
            //graphics.DrawString("Validation:", valueFont, foreground, LEFT_TEXT_HEADINGS, TOP_TEXT + (12 * 14));

        }

        private void AddWatermarkImage(Image watermark)
        {
            if (watermark == null)
                return;

            var matrix = new ColorMatrix() { Matrix33 = 0.25F };
            var attr = new ImageAttributes();
            attr.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
            graphics.DrawImage(watermark, new Rectangle(29, 254, 192, 192), 0, 0, 256, 256, GraphicsUnit.Pixel, attr);
        }

        public static IImageBuilder Initialize(IMapBuilder map, Image watermarkImage = null)
        {
            return new ImageBuilder(map, watermarkImage);
        }

        public IExpectImageBuilder AddBatonData(Baton batondata)
        {
            if (!batondata.IsCompleted)
                throw new ArgumentException("Baton is not in a valid state");

            baton = batondata;
            return this;
        }
        

        public Image Build()
        {
            var markers = new List<Marker>
            {
                new Marker()
                {
                    Color = Color.Green,
                    Label = "A",
                    Size = MarkerSize.NORMAL,
                    Point = new MapPoint(baton.StartLocation.Position.Lat.DecimalDegrees, baton.StartLocation.Position.Long.DecimalDegrees)
                },
                new Marker()
                {
                    Color = Color.Red,
                    Label = "B",
                    Size = MarkerSize.NORMAL,
                    Point = new MapPoint(baton.EndLocation.Position.Lat.DecimalDegrees, baton.EndLocation.Position.Long.DecimalDegrees)
                }
            };

            var largeGoogleMap = mapBuilder
                .SetSize(496, 250)
                .NoZoom()
                .NoCenter()
                .SetImageFormat(MapImageFormat.PNG32)
                .SetMapType(MapType.SATELLITE)
                .AddMarkers(markers);

            var smallGoogleMap = mapBuilder
                .SetSize(80, 80)
                .NoZoom()
                .NoCenter()
                .SetImageFormat(MapImageFormat.PNG32)
                .SetMapType(MapType.TERRAIN)
                .AddMarkers(markers);









            return bitmap;
        }
      
    }
}
