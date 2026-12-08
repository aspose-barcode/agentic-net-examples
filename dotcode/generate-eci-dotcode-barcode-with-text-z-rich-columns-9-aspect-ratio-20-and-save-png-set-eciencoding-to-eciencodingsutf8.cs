using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

class Program
{
    static void Main()
    {
        string outputPath = Path.Combine(Path.GetTempPath(), "DotCode_Zurich.png");

        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "Zürich"))
        {
            generator.Parameters.Barcode.DotCode.Columns = 9;
            generator.Parameters.Barcode.DotCode.AspectRatio = 2.0f;
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;

            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}