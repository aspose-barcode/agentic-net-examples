// Title: Generate ITF-14 barcode and save as PNG
// Description: Demonstrates creating an ITF‑14 barcode using Aspose.BarCode, setting the quiet zone coefficient, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure ITF‑14 specific parameters such as QuietZoneCoef while using the BarcodeGenerator class. Typical use cases include generating shipping or packaging barcodes for inventory systems. Developers often need to customize barcode appearance and export formats, and this snippet shows the essential steps.
// Prompt: Generate ITF‑14 barcode with default ITFParameters.BorderThickness, ITFParameters.QuietZoneCoef set to 30, and save PNG.
// Tags: itf-14, barcode, generation, png, aspose.barcode, quietzone

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an ITF‑14 barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a barcode, configures quiet zone, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF14.png");

        // Initialize the barcode generator with ITF-14 symbology and the data to encode.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
        {
            // Set the quiet zone coefficient to 30; the border thickness remains at its default value.
            generator.Parameters.Barcode.ITF.QuietZoneCoef = 30;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"ITF-14 barcode saved to: {outputPath}");
    }
}