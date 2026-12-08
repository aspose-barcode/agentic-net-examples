// Title: Create ITF-14 barcode with custom X-dimension and save as PNG
// Description: Demonstrates generating an ITF‑14 barcode, setting the X‑dimension to 4 pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension using the BarcodeGenerator class. Typical use cases include creating product packaging barcodes (ITF‑14) with precise sizing for printing. Developers often need to adjust dimensions and export to common image formats like PNG.
// Prompt: Create ITF‑14 barcode, set Parameters.Barcode.XDimension.Pixels to 4, and save PNG.
// Tags: itf-14, barcode, generation, xdimension, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating an ITF‑14 barcode, customizing its X‑dimension, and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF14.png");

        // Initialize the barcode generator with ITF‑14 symbology and the data to encode.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
        {
            // Set the X‑dimension (module width) to 4 pixels.
            gen.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a PNG image to the specified path.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}