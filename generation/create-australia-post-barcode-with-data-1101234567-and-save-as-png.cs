using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

class Program
{
    static void Main()
    {
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AustraliaPost.png");

        using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, "1101234567"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.BarHeight.Pixels = 50;
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Australia Post barcode saved to: {outputPath}");
    }
}