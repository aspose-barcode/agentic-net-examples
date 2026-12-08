using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

class Program
{
    static void Main()
    {
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "dotcode.png");
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "InfoX"))
        {
            generator.Parameters.Barcode.DotCode.Rows = 41;
            generator.Parameters.Barcode.DotCode.Columns = 80;
            generator.Parameters.Barcode.DotCode.AspectRatio = 1.5f;
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}