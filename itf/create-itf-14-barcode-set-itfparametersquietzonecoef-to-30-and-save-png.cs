// Title: Generate ITF‑14 barcode with custom quiet zone and save as PNG
// Description: Demonstrates creating an ITF‑14 barcode, adjusting the quiet zone coefficient, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as ITF-specific settings. It uses the BarcodeGenerator class with EncodeTypes.ITF14 and shows typical use cases like customizing quiet zones for printing standards. Developers often need to modify barcode appearance before exporting to image formats.
// Prompt: Create ITF‑14 barcode, set ITFParameters.QuietZoneCoef to 30, and save PNG.
// Tags: itf-14, barcode, quiet zone, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an ITF‑14 barcode with a custom quiet zone coefficient and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures the quiet zone, and writes the PNG file.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF14_QuietZone30.png");

        try
        {
            // Initialize barcode generator for ITF‑14 symbology with sample data
            var generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231");

            // Set quiet zone coefficient to 30 (30 times the module width)
            generator.Parameters.Barcode.ITF.QuietZoneCoef = 30;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);

            Console.WriteLine($"Barcode saved to {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation or saving
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}