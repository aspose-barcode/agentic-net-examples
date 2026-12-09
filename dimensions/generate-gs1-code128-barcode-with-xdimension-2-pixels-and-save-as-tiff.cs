// Title: Generate GS1 Code128 barcode with custom XDimension and save as TIFF
// Description: This example creates a GS1 Code128 barcode, sets the X-dimension to 2 pixels, and saves the image as a TIFF file.
// Category-Description: Demonstrates Aspose.BarCode generation features, specifically using BarcodeGenerator with EncodeTypes.GS1Code128, configuring barcode parameters such as XDimension, and exporting the result in TIFF format. Typical use cases include creating machine‑readable product identifiers for packaging and inventory systems. Developers often need to adjust visual properties and choose appropriate image formats for downstream processing.
// Prompt: Generate a GS1 Code128 barcode with XDimension 2 pixels and save as TIFF.
// Tags: gs1 code128, barcode generation, xdimension, tiff, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a GS1 Code128 barcode with a 2‑pixel X‑dimension and saving it as a TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its dimensions, and writes the TIFF file to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output TIFF file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Code128.tiff");

        // Initialize the barcode generator for GS1 Code128 with sample GS1 data.
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1Code128, "(01)12345678901231"))
        {
            // Configure the X-dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Render and save the barcode image as a TIFF file.
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}