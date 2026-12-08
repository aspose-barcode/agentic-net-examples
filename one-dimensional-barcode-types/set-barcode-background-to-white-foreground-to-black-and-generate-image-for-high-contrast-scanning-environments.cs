// Title: Generate high‑contrast Code128 barcode image with white background and black bars
// Description: Demonstrates how to create a Code128 barcode with a white background and black foreground, suitable for high‑contrast scanning environments.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to customize barcode appearance. Developers often need to adjust colors, size, and format when generating barcodes for printing or screen display, especially for scanners that require high contrast. The snippet shows typical steps: create output folder, configure colors, and save as PNG.
// Prompt: Set barcode background to white, foreground to black, and generate image for high‑contrast scanning environments.
// Tags: code128, barcode, generation, png, background, foreground, high-contrast, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a high‑contrast Code128 barcode image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a temporary folder, configures barcode colors, and saves the image as PNG.
    /// </summary>
    static void Main()
    {
        // Define output directory inside the system temporary folder
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated barcode image
        string outputPath = Path.Combine(outputDir, "high_contrast_barcode.png");

        // Initialize the barcode generator with Code128 symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set background to white for high contrast
            generator.Parameters.BackColor = Color.White;

            // Set barcode (foreground) color to black
            generator.Parameters.Barcode.BarColor = Color.Black;

            // Save the barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved
        Console.WriteLine($"Barcode image saved to: {outputPath}");
    }
}