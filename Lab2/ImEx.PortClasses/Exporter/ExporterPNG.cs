using Microsoft.Win32;
using ScottPlot;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Lab2.ImEx.PortClasses.Exporter
{
    public class ExporterPNG
    {
        private Plot _function;
        private Plot _density;

        private const string PATH_FUNC = "Func.png";
        private const string PATH_DENS = "Dens.png";

        public ExporterPNG(Plot function, Plot density)
        {
            _function = function;
            _density = density;
        }

        public void Export()
        {
            var bitmaps = ImgToSrc();

            BitmapSource mergedImage = MergeImages(bitmaps.imgFunc, bitmaps.imgDens);

            var dialog = new SaveFileDialog
            {
                Title = "Сохранить изображение",
                Filter = "PNG (*.png)|*.png",
                FileName = "image.png",
                DefaultExt = ".png",
                InitialDirectory = ""
            };

            dialog.ShowDialog();

            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(mergedImage));

            using var stream = new FileStream(
                    dialog.FileName,
                    FileMode.Create);

            encoder.Save(stream);
        }

        private (BitmapSource imgFunc, BitmapSource imgDens) ImgToSrc()
        {
            _function.SavePng(PATH_FUNC, 800, 600);
            _density.SavePng(PATH_DENS, 800, 600);

            BitmapImage bitmapFunc = new BitmapImage();
            using (var fs = new FileStream(PATH_FUNC, FileMode.Open, FileAccess.Read))
            {
                bitmapFunc.BeginInit();
                bitmapFunc.CacheOption = BitmapCacheOption.OnLoad;
                bitmapFunc.StreamSource = fs;
                bitmapFunc.EndInit();
                bitmapFunc.Freeze();
            }

            BitmapImage bitmapDens = new BitmapImage();
            using (var fs = new FileStream(PATH_DENS, FileMode.Open, FileAccess.Read))
            {
                bitmapDens.BeginInit();
                bitmapDens.CacheOption = BitmapCacheOption.OnLoad;
                bitmapDens.StreamSource = fs;
                bitmapDens.EndInit();
                bitmapDens.Freeze();
            }

            File.Delete(PATH_DENS);
            File.Delete(PATH_FUNC);

            return (bitmapFunc, bitmapDens);
        }

        private BitmapSource MergeImages(BitmapSource img1, BitmapSource img2)
        {
            int width = img1.PixelWidth;
            int height = img1.PixelHeight + img2.PixelHeight;

            var visual = new DrawingVisual();

            using (DrawingContext dc = visual.RenderOpen())
            {
                dc.DrawImage(img1,
                    new Rect(0, 0,
                    img1.PixelWidth,
                    img1.PixelHeight));

                dc.DrawImage(img2,
                    new Rect(0, img1.PixelHeight,
                    img2.PixelWidth,
                    img2.PixelHeight));
            }

            var result = new RenderTargetBitmap(
                    width,
                    height,
                    img1.DpiX,
                    img1.DpiY,
                    PixelFormats.Pbgra32);

            result.Render(visual);

            return result;
        }
    }
}
