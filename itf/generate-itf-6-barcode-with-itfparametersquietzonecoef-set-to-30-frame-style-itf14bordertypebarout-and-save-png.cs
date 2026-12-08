// Title: Generate ITF‑6 barcode with custom quiet zone and border, saved as PNG
// Description: Demonstrates creating an ITF‑6 barcode, setting a quiet zone coefficient of 30 and a BarOut border style, then saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure ITF symbology parameters such as QuietZoneCoef and BorderType using the BarcodeGenerator class. Typical use cases include generating compact numeric barcodes for inventory or shipping labels where precise quiet zone and framing are required. Developers often need to customize these settings to meet industry standards or scanner requirements.
// Prompt: Generate ITF‑6 barcode with ITFParameters.QuietZoneCoef set to 30, frame style ITF14BorderType.BarOut, and save PNG.
// Tags: itf6, barcode, generation, quietzone, border, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an ITF‑6 barcode with custom quiet zone and border settings,
/// then saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "ITF6_BarOut_QuietZone30.png");

        // Create a BarcodeGenerator for ITF‑6 symbology with the data "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF6, "123456"))
        {
            // Set the quiet zone coefficient to 30 (increases the blank margin around the barcode).
            generator.Parameters.Barcode.ITF.QuietZoneCoef = 30;

            // Apply a BarOut border style to the ITF‑6 barcode.
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.BarOut;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}