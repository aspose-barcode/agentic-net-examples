// Title: Generate Transparent PNG Barcode with Alpha Channel
// Description: Demonstrates setting a barcode's background to transparent and saving it as a PNG that preserves the alpha channel, useful for overlaying the barcode on other graphics.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to customize barcode appearance. Typical scenarios include creating barcodes for UI overlays, reports, or composite images where a transparent background is required. Developers often need to control colors, image formats, and transparency when integrating barcodes into graphic designs.
// Prompt: Set the background color to transparent and generate a PNG with alpha channel for overlay use.
// Tags: barcode, code128, generation, png, transparent background, alpha channel, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with a transparent background and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the output folder, configures the barcode generator, and writes the PNG file.
    /// </summary>
    static void Main()
    {
        // Determine a temporary directory for the output and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Build the full file path for the resulting PNG image
        string outputPath = Path.Combine(outputDir, "transparent_barcode.png");

        // Initialize the barcode generator with Code128 symbology and sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Set the background color to transparent (enables alpha channel in PNG)
            generator.Parameters.BackColor = Color.Transparent;

            // Optionally set the bar (foreground) color; default is black
            generator.Parameters.Barcode.BarColor = Color.Black;

            // Save the barcode as a PNG file, which supports the transparent background
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}