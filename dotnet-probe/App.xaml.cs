using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Probe
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var shot = e.Args.FirstOrDefault(a => a.StartsWith("--shot="));
            if (shot == null) return;
            var path = shot.Substring("--shot=".Length);
            Dispatcher.InvokeAsync(async () =>
            {
                await Task.Delay(800);
                var w = MainWindow;
                if (w == null) { Shutdown(2); return; }
                var width = (int)Math.Max(w.ActualWidth, w.Width);
                var height = (int)Math.Max(w.ActualHeight, w.Height);
                if (width <= 0 || height <= 0) { Shutdown(3); return; }
                var bmp = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
                bmp.Render(w);
                var enc = new PngBitmapEncoder();
                enc.Frames.Add(BitmapFrame.Create(bmp));
                using (var fs = File.Create(path)) enc.Save(fs);
                Console.WriteLine("shot " + path + " " + width + "x" + height);
                Shutdown(0);
            });
        }
    }
}
