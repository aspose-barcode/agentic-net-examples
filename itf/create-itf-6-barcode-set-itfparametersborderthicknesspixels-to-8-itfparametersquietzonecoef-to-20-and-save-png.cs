// Title: Generate ITF‑6 Barcode with Custom Border and Quiet Zone
// Description: Demonstrates creating an ITF‑6 barcode, adjusting its border thickness and quiet zone, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.ITF6. It covers typical use cases such as customizing visual parameters (border thickness, quiet zone) and exporting the barcode to a common image format. Developers working with barcode creation, especially for ITF‑6 symbology, can reference this pattern for quick integration.
// Prompt: Create ITF‑6 barcode, set ITFParameters.BorderThickness.Pixels to 8, ITFParameters.QuietZoneCoef to 20, and save PNG.
// Tags: itf-6, barcode, generation, border, quietzone, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an ITF‑6 barcode with custom visual settings
/// and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF6.png");

        // Create a BarcodeGenerator for ITF‑6 symbology with the data "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF6, "123456"))
        {
            // Set the border thickness to 8 pixels.
            generator.Parameters.Barcode.ITF.BorderThickness.Pixels = 8f;

            // Set the quiet zone coefficient to 20 (affects the white margin around the barcode).
            generator.Parameters.Barcode.ITF.QuietZoneCoef = 20;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"ITF‑6 barcode saved to: {outputPath}");
    }
}