using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

class Program
{
    static void Main()
    {
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCode_ECI.png");
        try
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "InfoY"))
            {
                // Set ECI encoding mode
                generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;
                generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;

                // Set layout
                generator.Parameters.Barcode.DotCode.Rows = 41;
                generator.Parameters.Barcode.DotCode.Columns = 80;
                generator.Parameters.Barcode.DotCode.AspectRatio = 2.0f;

                // Save as PNG
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}