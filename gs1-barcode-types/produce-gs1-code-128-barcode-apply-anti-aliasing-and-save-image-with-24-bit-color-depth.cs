// Title: Generate GS1 Code 128 Barcode with Anti-Aliasing and 24‑bit BMP Output
// Description: Creates a GS1 Code 128 barcode, applies anti‑aliasing, and saves it as a 24‑bit BMP image.
// Category-Description: This example demonstrates basic barcode generation using Aspose.BarCode. It showcases the BarcodeGenerator class with EncodeTypes, setting rendering parameters such as anti‑aliasing and colors, and exporting the result with BarCodeImageFormat. Developers frequently use these APIs to create GS1‑compliant barcodes for product labeling, inventory, and logistics applications.
// Prompt: Produce a GS1 Code 128 barcode, apply anti‑aliasing, and save the image with 24‑bit color depth.
// Tags: gs1 code128, barcode generation, anti-aliasing, bmp, 24-bit, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates how to generate a GS1 Code 128 barcode, enable anti‑aliasing,
/// and save the result as a 24‑bit BMP image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output BMP file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Code128.bmp");

        // GS1 Code 128 requires GS1‑formatted code text, e.g., (01)GTIN‑14.
        string gs1CodeText = "(01)01234567890128";

        // Create a barcode generator for GS1 Code 128 with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1Code128, gs1CodeText))
        {
            // Enable anti‑aliasing to improve visual quality.
            generator.Parameters.UseAntiAlias = true;

            // Optional: set explicit colors for the barcode and background.
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;

            // Save the barcode as a BMP image with 24‑bit color depth.
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"GS1 Code 128 barcode saved to: {outputPath}");
    }
}