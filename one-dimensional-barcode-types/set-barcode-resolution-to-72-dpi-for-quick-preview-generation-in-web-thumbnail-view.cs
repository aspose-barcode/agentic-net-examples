// Title: Generate QR Code preview with 72 DPI resolution
// Description: Demonstrates creating a QR code image at 72 DPI for fast thumbnail generation.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to configure barcode image resolution using the BarcodeGenerator class. Typical use cases include producing low‑resolution previews for web thumbnails or quick visual checks. Developers often need to adjust the Resolution property and save the result in common image formats such as PNG.
// Prompt: Set barcode resolution to 72 DPI for quick preview generation in a web thumbnail view.
// Tags: qr, resolution, preview, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides a simple demonstration of generating a QR code image with a custom resolution.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR code, sets its resolution to 72 DPI, and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory for the generated image.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");

        // Ensure the output directory exists.
        Directory.CreateDirectory(outputDir);

        // Build the full path for the preview image file.
        string outputPath = Path.Combine(outputDir, "preview.png");

        // Initialize the barcode generator with QR symbology and sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample"))
        {
            // Set the image resolution to 72 DPI for quick preview rendering.
            generator.Parameters.Resolution = 72f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the preview image has been saved.
        Console.WriteLine($"Barcode preview saved to: {outputPath}");
    }
}