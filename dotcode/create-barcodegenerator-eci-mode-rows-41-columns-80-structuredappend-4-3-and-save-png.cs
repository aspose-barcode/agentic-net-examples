using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

class Program
{
    static void Main()
    {
        string outputPath = "dotcode.png";

        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "Sample"))
        {
            // Set ECI mode
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;

            // Set rows and columns
            generator.Parameters.Barcode.DotCode.Rows = 41;
            generator.Parameters.Barcode.DotCode.Columns = 80;

            // Structured Append settings (4 barcodes total, this is barcode ID 3)
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 4;
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 3;

            // Save as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}