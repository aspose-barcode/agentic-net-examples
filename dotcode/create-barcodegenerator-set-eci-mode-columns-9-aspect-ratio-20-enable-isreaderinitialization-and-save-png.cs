using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

class Program
{
    static void Main(string[] args)
    {
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "dotcode.png");

        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "Aspose"))
        {
            // Set module size (optional)
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            // Set columns
            generator.Parameters.Barcode.DotCode.Columns = 9;

            // Set aspect ratio
            generator.Parameters.Barcode.DotCode.AspectRatio = 2.0f;

            // Enable reader initialization flag
            generator.Parameters.Barcode.DotCode.IsReaderInitialization = true;

            // Set ECI mode
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;

            // Save as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}