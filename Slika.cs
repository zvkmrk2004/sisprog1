using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace Projekat
{
    public class Slika
    {
        private byte[] data;

        public Slika(byte[] data)
        {
            this.data = data;
        }

        public byte[] GetData()
        {
            return data;
        }

        public long Size { get => data.Length; }

        public static Slika? ObradiSliku(string path)
        {
            Slika? slika = null;
            try
            {
                ColorMatrix red = new ColorMatrix((float)1, (float)0, (float)0, (float)0,
                                                (float)0, (float)0, (float)0, (float)0,
                                                (float)0, (float)0, (float)0, (float)0,
                                                (float)0, (float)0, (float)0, (float)0,
                                                (float)0, (float)0, (float)0, (float)0);
                ColorMatrix blue = new ColorMatrix((float)0, (float)1, (float)0, (float)0,
                                                    (float)0, (float)0, (float)0, (float)0,
                                                    (float)0, (float)0, (float)0, (float)0,
                                                    (float)0, (float)0, (float)0, (float)0,
                                                    (float)0, (float)0, (float)0, (float)0);
                ColorMatrix green = new ColorMatrix((float)0, (float)0, (float)1, (float)0,
                                                    (float)0, (float)0, (float)0, (float)0,
                                                    (float)0, (float)0, (float)0, (float)0,
                                                    (float)0, (float)0, (float)0, (float)0,
                                                    (float)0, (float)0, (float)0, (float)0);
                ColorMatrix yellow = new ColorMatrix((float)1, (float)0, (float)1, (float)0,
                                                    (float)0, (float)0, (float)0, (float)0,
                                                    (float)0, (float)0, (float)0, (float)0,
                                                    (float)0, (float)0, (float)0, (float)0,
                                                    (float)0, (float)0, (float)0, (float)0);
                ColorMatrix purple = new ColorMatrix((float)1, (float)1, (float)0, (float)0,
                                                    (float)0, (float)0, (float)0, (float)0,
                                                    (float)0, (float)0, (float)0, (float)0,
                                                    (float)0, (float)0, (float)0, (float)0,
                                                    (float)0, (float)0, (float)0, (float)0);
                ColorMatrix cyan = new ColorMatrix((float)0, (float)1, (float)1, (float)0,
                                                    (float)0, (float)0, (float)0, (float)0,
                                                    (float)0, (float)0, (float)0, (float)0,
                                                    (float)0, (float)0, (float)0, (float)0,
                                                    (float)0, (float)0, (float)0, (float)0);
                string inputPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\..\Slike", path));
                if (!File.Exists(inputPath) || string.IsNullOrEmpty(path))
                    return null;

                byte[] slikaPolja = File.ReadAllBytes(inputPath);

                using Image original = Image.Load(slikaPolja);
                using MemoryStream ms = new MemoryStream();

                using Image gif = original.Clone(x => x.Filter(red));
                gif.Frames.RootFrame.Metadata.GetGifMetadata().FrameDelay = 50;

                using Image frame1 = original.Clone(x => x.Filter(green));
                frame1.Frames.RootFrame.Metadata.GetGifMetadata().FrameDelay = 50;
                gif.Frames.AddFrame(frame1.Frames.RootFrame);

                using Image frame2 = original.Clone(x => x.Filter(blue));
                frame2.Frames.RootFrame.Metadata.GetGifMetadata().FrameDelay = 50;
                gif.Frames.AddFrame(frame2.Frames.RootFrame);

                using Image frame3 = original.Clone(x => x.Filter(red));
                frame3.Frames.RootFrame.Metadata.GetGifMetadata().FrameDelay = 50;
                gif.Frames.AddFrame(frame3.Frames.RootFrame);

                using Image frame4 = original.Clone(x => x.Filter(yellow));
                frame4.Frames.RootFrame.Metadata.GetGifMetadata().FrameDelay = 50;
                gif.Frames.AddFrame(frame4.Frames.RootFrame);

                using Image frame5 = original.Clone(x => x.Filter(purple));
                frame5.Frames.RootFrame.Metadata.GetGifMetadata().FrameDelay = 50;
                gif.Frames.AddFrame(frame5.Frames.RootFrame);

                using Image frame6 = original.Clone(x => x.Filter(cyan));
                frame6.Frames.RootFrame.Metadata.GetGifMetadata().FrameDelay = 50;
                gif.Frames.AddFrame(frame6.Frames.RootFrame);

                gif.Metadata.GetGifMetadata().RepeatCount = 0;
                gif.SaveAsGif(ms);
                slika = new Slika(ms.ToArray());
            }
            catch (Exception)
            {
                return null;
            }

            return slika;
        }
    }
}