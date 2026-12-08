// Title: Generate ITF‑14 barcode with custom border and X-dimension
// Description: Demonstrates creating an ITF‑14 barcode, setting a bar border style and a specific X-dimension, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension and ITF‑14 border style using the BarcodeGenerator class. Typical use cases include generating product packaging barcodes with precise sizing and visual framing. Developers often need to customize symbology settings and export the result to common image formats.
// Prompt: Generate ITF‑14 barcode with frame style ITF14BorderType.Bar, Parameters.Barcode.XDimension.Pixels set to 5, and save PNG.
// Tags: itf-14, barcode generation, png, aspose.barcode, xdimension, border style

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an ITF‑14 barcode with a bar border,
/// sets the X‑dimension to 5 pixels, and saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Barcodes");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the output PNG file.
        string outputPath = Path.Combine(outputDir, "ITF14_Bar.png");

        // Initialize the barcode generator for ITF‑14 symbology with the provided data.
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
        {
            // Set the X‑dimension (module width) to 5 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Apply a bar border around the ITF‑14 barcode.
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.Bar;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}