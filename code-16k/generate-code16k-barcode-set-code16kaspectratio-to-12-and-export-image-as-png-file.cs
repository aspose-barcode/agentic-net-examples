// Title: Generate Code16K barcode with custom aspect ratio and save as PNG
// Description: Demonstrates creating a Code16K barcode, adjusting its aspect ratio, and exporting the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as X‑dimension and aspect ratio using the BarcodeGenerator class. Typical use cases include generating high‑density Code16K barcodes for inventory or tracking systems, where developers need fine‑tuned control over barcode appearance before saving to common image formats like PNG.
// Prompt: Generate a Code16K barcode, set Code16K.AspectRatio to 12, and export the image as PNG file.
// Tags: code16k, barcode, aspectratio, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Program demonstrating Code16K barcode generation with custom aspect ratio and PNG export.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures parameters, saves as PNG, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "Code16K.png");

        // Initialize barcode generator for Code16K symbology with sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, "Aspose.Barcode"))
        {
            // Set module width (X‑dimension) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Adjust the aspect ratio to 12 (wide bars relative to height)
            generator.Parameters.Barcode.Code16K.AspectRatio = 12f;

            // Save the generated barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Code16K barcode saved to: {outputPath}");
    }
}