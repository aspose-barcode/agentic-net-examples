// Title: Create ITF-14 barcode with custom X-dimension and save as PNG
// Description: Demonstrates generating an ITF‑14 barcode, adjusting the X‑dimension to 2 pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as X‑dimension using the BarcodeGenerator class. Typical use cases include creating product packaging barcodes (e.g., ITF‑14) with precise sizing requirements. Developers often need to customize dimensions, symbology, and output formats when integrating barcode creation into .NET applications.
// Prompt: Create ITF‑14 barcode, set Parameters.Barcode.XDimension.Pixels to 2, and save PNG.
// Tags: itf-14, barcode, generation, x-dimension, png, aspnet, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an ITF‑14 barcode with a custom X‑dimension and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates and saves the barcode.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF14.png");

        // Initialize the barcode generator with ITF‑14 symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
        {
            // Set the X‑dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"ITF-14 barcode saved to: {outputPath}");
    }
}