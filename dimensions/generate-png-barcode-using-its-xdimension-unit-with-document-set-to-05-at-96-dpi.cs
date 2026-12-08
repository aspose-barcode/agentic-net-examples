using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

class Program
{
    static void Main()
    {
        // Define output file path
        string outputPath = "barcode.png";

        // Create a barcode generator for Code128 with sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Set XDimension to 0.5 in Document units
            generator.Parameters.Barcode.XDimension.Document = 0.5f;

            // Set resolution to 96 dpi (default, but set explicitly)
            generator.Parameters.Resolution = 96f;

            // Save the barcode as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}