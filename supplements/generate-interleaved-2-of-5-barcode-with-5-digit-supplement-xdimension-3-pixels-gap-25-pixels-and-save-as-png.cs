// Title: Generate Interleaved 2‑of‑5 barcode with 5‑digit supplement and custom dimensions
// Description: Creates an Interleaved 2‑of‑5 barcode, adds a 5‑digit supplement, sets XDimension to 3 pixels and supplement gap to 25 pixels, then saves the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to configure barcode parameters such as XDimension, supplement data, and spacing using the BarcodeGenerator class. Typical use cases include creating high‑density numeric barcodes with supplemental information for inventory, shipping, or retail applications. Developers often need to customize size, add supplements, and export the result to common image formats.
// Prompt: Generate an Interleaved 2‑of‑5 barcode with a 5‑digit supplement, XDimension 3 pixels, gap 25 pixels, and save as PNG.
// Tags: interleaved2of5, supplement, xdimension, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generation of an Interleaved 2‑of‑5 barcode with a 5‑digit supplement,
/// custom XDimension, and custom supplement spacing, then saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Interleaved2of5_Supplement5.png");

        // Initialize the barcode generator with the Interleaved2of5 symbology and primary data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Interleaved2of5, "1234567890"))
        {
            // Set the X-dimension (module width) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Add a 5‑digit supplement to the barcode.
            generator.Parameters.Barcode.Supplement.SupplementData = "12345";

            // Define the gap between the main barcode and the supplement as 25 pixels.
            generator.Parameters.Barcode.Supplement.SupplementSpace.Pixels = 25f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}