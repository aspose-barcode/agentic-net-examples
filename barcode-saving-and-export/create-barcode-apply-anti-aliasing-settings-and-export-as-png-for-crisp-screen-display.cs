// Title: Generate Code128 barcode with anti-aliasing and save as PNG
// Description: Demonstrates creating a Code128 barcode, enabling anti‑aliasing, setting a high resolution, and exporting to a PNG file for clear on‑screen rendering.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to configure barcode appearance using the BarcodeGenerator class. Typical use cases include producing high‑quality barcodes for web pages, mobile apps, or digital documents where crisp visual quality is required. Developers often adjust anti‑aliasing, resolution, and module size to meet screen display standards.
// Prompt: Create a barcode, apply anti‑aliasing settings, and export as PNG for crisp screen display.
// Tags: code128, barcode, generation, anti-aliasing, png, resolution, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode, applies anti‑aliasing,
/// sets a high resolution, and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the PNG file
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Create a barcode generator for Code128 with the desired text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Enable anti-aliasing for smoother edges
            generator.Parameters.UseAntiAlias = true;

            // Set a high resolution (300 DPI) for crisp screen display
            generator.Parameters.Resolution = 300f;

            // Optional: adjust the module (X) size in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}