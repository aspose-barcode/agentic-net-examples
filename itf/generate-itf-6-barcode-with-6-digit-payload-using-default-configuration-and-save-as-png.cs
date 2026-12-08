// Title: Generate ITF‑6 barcode and save as PNG
// Description: Demonstrates creating a 6‑digit ITF‑6 barcode using Aspose.BarCode default settings and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.ITF6. Typical use cases include generating compact numeric barcodes for inventory, shipping, or retail applications. Developers often need to create barcodes quickly with default configurations and export them to common image formats such as PNG.
// Prompt: Generate an ITF‑6 barcode with a 6‑digit payload using default configuration and save as PNG.
// Tags: itf-6, barcode, generation, png, aspose.barcode, encode-types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an ITF‑6 barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode and writes the output path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF6.png");

        // Initialize the barcode generator with ITF‑6 symbology and a 6‑digit payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.ITF6, "123456"))
        {
            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"ITF‑6 barcode saved to: {outputPath}");
    }
}