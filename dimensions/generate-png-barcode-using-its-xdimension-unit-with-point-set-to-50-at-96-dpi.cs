using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

class Program
{
    static void Main(string[] args)
    {
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Parameters.Barcode.XDimension.Point = 50f;
            generator.Parameters.Resolution = 96f;
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}