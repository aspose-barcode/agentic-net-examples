using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

class Program
{
    static void Main()
    {
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeAspectRatio0.8.png");
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.DotCode, "AspectRatio4"))
        {
            gen.Parameters.Barcode.XDimension.Pixels = 10;
            gen.Parameters.Barcode.DotCode.AspectRatio = 0.8f;
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}