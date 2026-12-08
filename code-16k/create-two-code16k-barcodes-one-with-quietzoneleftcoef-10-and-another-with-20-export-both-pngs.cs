// Title: Generate Code16K Barcodes with Custom Quiet Zone Coefficients
// Description: Demonstrates creating two Code16K barcodes with different QuietZoneLeftCoef values and saving them as PNG images.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to configure barcode parameters such as XDimension and quiet zone coefficients using the BarcodeGenerator class. Typical use cases include customizing barcode appearance for printing or display, where precise control over quiet zones is required. Developers often need to adjust these settings to meet scanner specifications or layout constraints.
// Prompt: Create two Code16K barcodes, one with QuietZoneLeftCoef 10 and another with 20, export both PNGs.
// Tags: code16k, quietzone, barcode, generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates Code16K barcodes with custom quiet zone coefficients.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates two barcodes with different quiet zone settings and saves them as PNG files.
    /// </summary>
    static void Main()
    {
        // Determine the directory where the output images will be saved.
        string outputDir = Directory.GetCurrentDirectory();

        // Create the first barcode with QuietZoneLeftCoef = 10 (and matching right coefficient).
        using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, "Aspose.Barcode"))
        {
            // Set the module width (X-dimension) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            // Configure quiet zone coefficients for the Code16K symbology.
            generator.Parameters.Barcode.Code16K.QuietZoneLeftCoef = 10;
            generator.Parameters.Barcode.Code16K.QuietZoneRightCoef = 10;

            // Build the full file path for the first PNG image.
            string path = Path.Combine(outputDir, "Code16KQuietZoneL10R10.png");
            // Save the generated barcode as a PNG file.
            generator.Save(path, BarCodeImageFormat.Png);
        }

        // Create the second barcode with QuietZoneLeftCoef = 20 (and matching right coefficient).
        using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, "Aspose.Barcode"))
        {
            // Set the module width (X-dimension) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            // Configure quiet zone coefficients for the Code16K symbology.
            generator.Parameters.Barcode.Code16K.QuietZoneLeftCoef = 20;
            generator.Parameters.Barcode.Code16K.QuietZoneRightCoef = 20;

            // Build the full file path for the second PNG image.
            string path = Path.Combine(outputDir, "Code16KQuietZoneL20R20.png");
            // Save the generated barcode as a PNG file.
            generator.Save(path, BarCodeImageFormat.Png);
        }

        // Inform the user that the barcode images have been created.
        Console.WriteLine("Barcodes generated successfully.");
    }
}