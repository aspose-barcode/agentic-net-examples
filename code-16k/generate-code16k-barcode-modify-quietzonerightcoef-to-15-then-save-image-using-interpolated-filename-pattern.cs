using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

class Program
{
    static void Main()
    {
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        string fileName = $"Code16K_QuietZoneRight15_{DateTime.Now:yyyyMMdd_HHmmss}.png";
        string filePath = Path.Combine(outputDir, fileName);

        using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, "Aspose.Barcode"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Parameters.Barcode.Code16K.QuietZoneRightCoef = 15;
            generator.Save(filePath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Barcode saved to: {filePath}");
    }
}