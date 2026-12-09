using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Text;

namespace AsposeBarcodeExample
{
    public class AsposeFontsLoader
    {
        public static void RegisterFontFromFile(string fontName)
        {
            using (Stream fontStream = new FileStream(fontName, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                RegisterFontFromStream(fontStream);
            }
        }

        public static void RegisterFontFromStream(Stream fontStream)
        {
            PrivateFontCollection collection = new PrivateFontCollection();
            AddFontData(collection, fontStream);
            InstalledFontCollection installed = new InstalledFontCollection();
            installed.AddFamilies(collection.Families);
        }

        public static void AddFontData(PrivateFontCollection privateCollection, Stream fontStream)
        {
            byte[] fontData = new byte[fontStream.Length];
            fontStream.Position = 0;
            fontStream.Read(fontData, 0, fontData.Length);
            IntPtr dataPointer = System.Runtime.InteropServices.Marshal.AllocHGlobal(fontData.Length);
            try
            {
                System.Runtime.InteropServices.Marshal.Copy(fontData, 0, dataPointer, fontData.Length);
                privateCollection.AddMemoryFont(dataPointer, fontData.Length);
            }
            finally
            {
                System.Runtime.InteropServices.Marshal.FreeHGlobal(dataPointer);
            }
        }
    }

    class Program
    {
        static void Main()
        {
            string fontPath = Path.Combine(Environment.CurrentDirectory, "customfont.ttf");
            if (!File.Exists(fontPath))
            {
                Console.WriteLine($"Font file not found: {fontPath}");
                return;
            }

            AsposeFontsLoader.RegisterFontFromFile(fontPath);

            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Parameters.Barcode.BarHeight.Pixels = 80;
                generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;
                generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = Path.GetFileNameWithoutExtension(fontPath);
                generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f;
                string outputPath = Path.Combine(Environment.CurrentDirectory, "code128.png");
                generator.Save(outputPath, BarCodeImageFormat.Png);
                Console.WriteLine($"Barcode saved to {outputPath}");
            }
        }
    }
}