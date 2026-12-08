using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

class Program
{
    static void Main()
    {
        string outputDir = Path.Combine(Environment.CurrentDirectory, "output");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "DotCodeStructuredAppend.png");

        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "Aspose"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 10;
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 5;
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 1;
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}