using EW.Duenna.Interfaces;
using EW.Duenna.Map;
using EW.Duenna.Properties;
using EW.FlightSimulator.Common;
using EW.FlightSimulator.Common.Interfaces;
using EW.FlightSimulator.Common.Units;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace EW.Duenna.Builders
{
    public sealed class ImageBuilder : IImageBuilder, IExpectBatonData, IExpectImageBuilder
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

        private readonly IMapBuilder mapBuilder;
        private readonly Image watermark;

        private ILogger logger = NullLogger.Instance;

        private Baton baton;
        private Bitmap bitmap;
        private Graphics graphics;

        private Image largeMap;
        private Image smallMap;

        private ImageBuilder(IMapBuilder map, Image watermark)
        {
            mapBuilder = map;
            this.watermark = watermark;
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

        public static IImageBuilder CreateBuilder(IMapBuilder map, Image watermarkImage = null)
        {
            if (watermarkImage == null)
                watermarkImage = Resources.DuennaIcon;

            return new ImageBuilder(map, watermarkImage);
        }

        public IExpectBatonData Initialize()
        {
            largeMap = Resources.staticmap;
            smallMap = null;
            baton = null;
            bitmap = new Bitmap(IMAGE_WIDTH, IMAGE_HEIGHT);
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
            graphics.DrawString("Distance:", valueFont, foreground, RIGHT_TEXT_SUBHEADINGS, TOP_HEADER_SECTION_2 + (12 * 1));
            graphics.DrawString("Flight Time:", valueFont, foreground, RIGHT_TEXT_SUBHEADINGS, TOP_HEADER_SECTION_2 + (12 * 2));
            graphics.DrawString("Baton Time:", valueFont, foreground, RIGHT_TEXT_SUBHEADINGS, TOP_HEADER_SECTION_2 + (12 * 3));
            graphics.DrawString("Flight Result:", valueFont, foreground, RIGHT_TEXT_SUBHEADINGS, TOP_HEADER_SECTION_2 + (12 * 4));

            graphics.DrawString("Validation:", valueFont, foreground, LEFT_TEXT_HEADINGS, TOP_HEADER_SECTION_2 + (12 * 7));
  
            return this;
        }

        public IExpectImageBuilder AddBatonData(Baton batondata)
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");

            if (!batondata.IsCompleted)
                throw new ArgumentException("Baton is not in a valid state");

            baton = batondata;


            graphics.DrawString(baton.GetStartTime(true), valueFont, foreground, LEFT_TEXT_VALUES, TOP_HEADER_SECTION_1 + (12 * 1));
            graphics.DrawString(baton.StartLocation.FSLocalTime.ToLongString(), valueFont, foreground, LEFT_TEXT_VALUES, TOP_HEADER_SECTION_1 + (12 * 2));
            graphics.DrawString($"{baton.StartLocation.GrossWeight.TotalKilograms:N1} kgs", valueFont, foreground, LEFT_TEXT_VALUES, TOP_HEADER_SECTION_1 + (12 * 3));
            graphics.DrawString(baton.StartLocation.Position.ToString(true, "s", 1), valueFont, foreground, LEFT_TEXT_VALUES, TOP_HEADER_SECTION_1 + (12 * 4));
            graphics.DrawString($"{baton.StartLocation.Airport.ICAO} - {baton.StartLocation.AirportDistance.TotalNauticalMiles:N1} nm", valueFont, foreground, LEFT_TEXT_VALUES, TOP_HEADER_SECTION_1 + (12 * 5));

            graphics.DrawString(baton.GetEndTime(true), valueFont, foreground, LEFT_TEXT_VALUES, TOP_HEADER_SECTION_2 + (12 * 1));
            graphics.DrawString(baton.EndLocation.FSLocalTime.ToLongString(), valueFont, foreground, LEFT_TEXT_VALUES, TOP_HEADER_SECTION_2 + (12 * 2));
            graphics.DrawString($"{baton.EndLocation.GrossWeight.TotalKilograms:N1} kgs", valueFont, foreground, LEFT_TEXT_VALUES, TOP_HEADER_SECTION_2 + (12 * 3));
            graphics.DrawString(baton.EndLocation.Position.ToString(true, "s", 1), valueFont, foreground, LEFT_TEXT_VALUES, TOP_HEADER_SECTION_2 + (12 * 4));
            graphics.DrawString($"{baton.EndLocation.Airport.ICAO} - {baton.EndLocation.AirportDistance.TotalNauticalMiles:N1} nm", valueFont, foreground, LEFT_TEXT_VALUES, TOP_HEADER_SECTION_2 + (12 * 5));

            graphics.DrawString($"[{baton.Aircraft.EngineType.ToString().Substring(0,1).ToUpper()}{baton.Aircraft.EngineCount}] {baton.Aircraft.Name}", valueFont, foreground, RIGHT_TEXT_VALUES, TOP_HEADER_SECTION_1 + (12 * 1));
            graphics.DrawString($"{baton.EnrouteData.MaxGS.TotalKnots:N1} kts / {baton.EnrouteData.AvgGS.TotalKnots:N1} kts", valueFont, foreground, RIGHT_TEXT_VALUES, TOP_HEADER_SECTION_1 + (12 * 2));
            graphics.DrawString($"{baton.EnrouteData.MaxIAS.TotalKnots:N1} kts / {baton.EnrouteData.AvgIAS.TotalKnots:N1} kts", valueFont, foreground, RIGHT_TEXT_VALUES, TOP_HEADER_SECTION_1 + (12 * 3));
            graphics.DrawString($"{baton.EnrouteData.MaxAlt.TotalFeet:N1} ft / {baton.EnrouteData.AvgAlt.TotalFeet:N1} ft", valueFont, foreground, RIGHT_TEXT_VALUES, TOP_HEADER_SECTION_1 + (12 * 4));
            graphics.DrawString($"{baton.EnrouteData.AvgHW.TotalKnots:N1} kts", valueFont, foreground, RIGHT_TEXT_VALUES, TOP_HEADER_SECTION_1 + (12 * 5));

            graphics.DrawString($"{baton.EnrouteData.FlightDistance.TotalNauticalMiles:N1} nm / {baton.StartLocation.Airport.Position.DistanceTo(baton.EndLocation.Airport.Position).TotalNauticalMiles:N1} nm", valueFont, foreground, RIGHT_TEXT_VALUES, TOP_HEADER_SECTION_2 + (12 * 1));
            graphics.DrawString($"{baton.EnrouteData.FlightTime:hh\\:mm\\:ss}", valueFont, foreground, RIGHT_TEXT_VALUES, TOP_HEADER_SECTION_2 + (12 * 2));
            graphics.DrawString($"{baton.GetBatonTime("hh\\:mm\\:ss", true)}", valueFont, foreground, RIGHT_TEXT_VALUES, TOP_HEADER_SECTION_2 + (12 * 3));
            graphics.DrawString($"{baton.GetValidationID()}", valueFont, foreground, LEFT_TEXT_VALUES, TOP_HEADER_SECTION_2 + (12 * 7));

            return this;
        }

        //private string OutputDateTime(InternetDateTime iDateTime, DateTime sDateTime)
        //{
        //    if (iDateTime.Type == InternetDateTime.DateTimeType.INTERNET)
        //        return iDateTime.NetDateTime.ToLongString() + " (I)";
        //    else
        //        return sDateTime.ToLongString() + " (S)";
        //}

        public async Task<Image> BuildAsync()
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");

            try
            {
                //await GetGoogleImages();
                await GetMapImages();
            }
            catch (Exception ex)
            {
                logger.LogError(ex);
            }

            graphics.DrawImage(largeMap, 2, 2);

            if (smallMap != null)
                graphics.DrawImage(smallMap, 2, 2);

            graphics.DrawString($"Created by FS-Duenna v{baton.DuennaVersion} / {DateTime.UtcNow.ToLongString()} / © Eamonn Watson", copyFont, foreground, 4, IMAGE_HEIGHT - 12);

            if (baton.FlightStatus == Enums.FlightStatus.ABORTED)
            {
                graphics.DrawRectangle(new Pen(borderFailed, 2), 1, 1, IMAGE_WIDTH - 2, IMAGE_HEIGHT - 2);
                graphics.DrawString("ABORTED FLIGHT", resultFont, textFailed, RIGHT_TEXT_VALUES, TOP_HEADER_SECTION_2 + (12 * 4));
            }
            else if (baton.FlightStatus == Enums.FlightStatus.CRASHED)
            {
                graphics.DrawRectangle(new Pen(borderFailed, 2), 1, 1, IMAGE_WIDTH - 2, IMAGE_HEIGHT - 2);
                graphics.DrawString("CRASHED", resultFont, textFailed, RIGHT_TEXT_VALUES, TOP_HEADER_SECTION_2 + (12 * 4));
            }
            else if (baton.FlightStatus == Enums.FlightStatus.INVALID)
            {
                graphics.DrawRectangle(new Pen(borderFailed, 2), 1, 1, IMAGE_WIDTH - 2, IMAGE_HEIGHT - 2);
                graphics.DrawString("INVALID FLIGHT", resultFont, textFailed, RIGHT_TEXT_VALUES, TOP_HEADER_SECTION_2 + (12 * 4));
            }
            else if (baton.FlightStatus == Enums.FlightStatus.CAUTION)
            {
                graphics.DrawRectangle(new Pen(borderCaution, 2), 1, 1, IMAGE_WIDTH - 2, IMAGE_HEIGHT - 2);
                graphics.DrawString("POSSIBLE VIOLATION", resultFont, textCaution, RIGHT_TEXT_VALUES, TOP_HEADER_SECTION_2 + (12 * 4));
            }
            else if (baton.FlightStatus == Enums.FlightStatus.VALID)
            {
                graphics.DrawRectangle(new Pen(borderValid, 2), 1, 1, IMAGE_WIDTH - 2, IMAGE_HEIGHT - 2);
                graphics.DrawString("VALID FLIGHT", resultFont, textValid, RIGHT_TEXT_VALUES, TOP_HEADER_SECTION_2 + (12 * 4));
            }

#if BETA
            graphics.DrawString("BETA", watermarkFont, textFailed, 375, IMAGE_HEIGHT - 35);
#elif RC
            graphics.DrawString("RC", watermarkFont, textFailed, 375, IMAGE_HEIGHT - 35);
#endif 

            graphics.TranslateTransform(0, 450);
            graphics.RotateTransform(-90);
            graphics.DrawString(baton.FlightSimulator.FlightSimulator.ShortName, fsVersionFont, foreground, 10, 482);

            var outputImage = new Bitmap(bitmap);

            graphics.Dispose();
            bitmap.Dispose();

            return outputImage;
        }

        public Image Build()
            => BuildAsync().Result;

        //private async Task GetGoogleImages()
        //{
        //    var path = new PolyLine()
        //    {
        //        EncodePoints = true,
        //        LineColor = Color.FromArgb(128,0,255,255),
        //        Geodesic = true,
        //        Weight = 5
        //    };

        //    foreach (var item in baton.FlightPoints)
        //    {
        //        path.AddPoint(item.Position.Lat.DecimalDegrees, item.Position.Long.DecimalDegrees);
        //    }

        //    largeMap = await mapBuilder
        //        .Initialize()
        //        .SetSize(250, 496)
        //        .NoZoom()
        //        .NoCenter()
        //        .SetImageFormat(MapImageFormat.PNG32)
        //        .SetMapType(MapType.HYBRID)
        //        .AddMarker(MarkerSize.NORMAL, Color.Green, "A", baton.StartLocation.Position.Lat.DecimalDegrees, baton.StartLocation.Position.Long.DecimalDegrees)
        //        .AddMarker(MarkerSize.NORMAL, Color.Red, "B", baton.EndLocation.Position.Lat.DecimalDegrees, baton.EndLocation.Position.Long.DecimalDegrees)
        //        .NoMoreMarkers()
        //        .AddPath(path)
        //        .RenderAsync();

        //    smallMap = await mapBuilder
        //        .Initialize()
        //        .SetSize(80, 80)
        //        .SetZoom(0)
        //        .NoCenter()
        //        .SetImageFormat(MapImageFormat.PNG32)
        //        .SetMapType(MapType.TERRAIN)
        //        .AddMarker(MarkerSize.TINY, Color.Green, string.Empty, baton.StartLocation.Position.Lat.DecimalDegrees, baton.StartLocation.Position.Long.DecimalDegrees)
        //        .AddMarker(MarkerSize.TINY, Color.Red, string.Empty, baton.EndLocation.Position.Lat.DecimalDegrees, baton.EndLocation.Position.Long.DecimalDegrees)
        //        .NoMoreMarkers()
        //        .AddNoPath()
        //        .RenderAsync();

        //}

        //private async Task GetMapBoxImages()
        //{
        //    var path = new PolyLine()
        //    {
        //        EncodePoints = true,
        //        LineColor = Color.FromArgb(128, 0, 255, 255),
        //        Geodesic = true,
        //        Weight = 5
        //    };

        //    foreach (var item in baton.FlightPoints)
        //    {
        //        path.AddPoint(item.Position.Lat.DecimalDegrees, item.Position.Long.DecimalDegrees);
        //    }

        //    largeMap = await mapBuilder
        //        .Initialize()
        //        .SetSize(250, 496)
        //        .NoZoom()
        //        .NoCenter()
        //        .SetImageFormat(MapImageFormat.PNG32)
        //        .SetMapType(MapType.HYBRID)
        //        .AddMarker(MarkerSize.NORMAL, Color.FromArgb(255,0,255,128), "airport", baton.StartLocation.Position.Lat.DecimalDegrees, baton.StartLocation.Position.Long.DecimalDegrees)
        //        .AddMarker(MarkerSize.NORMAL, Color.Red, "airport", baton.EndLocation.Position.Lat.DecimalDegrees, baton.EndLocation.Position.Long.DecimalDegrees)
        //        .NoMoreMarkers()
        //        .AddPath(path)
        //        .RenderAsync();

        //    var centerImage = GeoPosition.GetCentralGeoPosition(new List<GeoPosition>() { baton.StartLocation.Position, baton.EndLocation.Position });

        //    smallMap = await mapBuilder
        //        .Initialize()
        //        .SetSize(80, 80)
        //        .SetZoom(0)
        //        .SetCenter(centerImage.Lat.DecimalDegrees, centerImage.Long.DecimalDegrees)
        //        .SetImageFormat(MapImageFormat.PNG32)
        //        .SetMapType(MapType.TERRAIN)
        //        .AddMarker(MarkerSize.TINY, Color.FromArgb(255, 0, 255, 128), "a", baton.StartLocation.Position.Lat.DecimalDegrees, baton.StartLocation.Position.Long.DecimalDegrees)
        //        .AddMarker(MarkerSize.TINY, Color.Red, "b", baton.EndLocation.Position.Lat.DecimalDegrees, baton.EndLocation.Position.Long.DecimalDegrees)
        //        .NoMoreMarkers()
        //        .AddNoPath()
        //        .RenderAsync();


        //}

        private async Task GetMapImages()
        {
            mapBuilder.SetOptions(options => 
            {
                options.StartingPoint = baton.StartLocation.Position;
                options.EndingPoint = baton.EndLocation.Position;
                options.Path = baton.FlightPoints.Select(point => point.Position).ToList();
            });

            largeMap = await mapBuilder.GetLargeMapAsync();
            smallMap = await mapBuilder.GetSmallMapAsync();
        }

        public void AttachLogger(ILogger logger)
        {
            this.logger = logger;
        }
    }
}
