// Title: Create ITF‑14 barcode with custom border thickness and save as PNG
// Description: Demonstrates generating an ITF‑14 barcode, adjusting the border thickness to 15 pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as X-dimension and ITF-specific border thickness using the BarcodeGenerator class. Typical use cases include creating product packaging barcodes (e.g., ITF‑14) with customized visual appearance for printing or digital display. Developers often need to modify barcode visual properties before rendering the image.
// Prompt: Create ITF‑14 barcode, set ITFParameters.BorderThickness.Pixels to 15, and save PNG.
// Tags: itf14, barcode, generation, borderthickness, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating an ITF‑14 barcode with a custom border thickness and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF14_Border15.png");

        // Initialize the barcode generator with ITF‑14 symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
        {
            // Optional: set the module (X) size to 2 pixels for finer resolution.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Set the ITF‑14 specific border thickness to 15 pixels.
            generator.Parameters.Barcode.ITF.BorderThickness.Pixels = 15f;

            // Render and save the barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}