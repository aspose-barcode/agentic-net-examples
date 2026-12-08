// Title: Generate QR barcode with transparent background
// Description: Demonstrates how to create a QR code image with a transparent background, suitable for overlaying on video streams or other graphics.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and image format settings to produce PNG barcodes with custom colors and transparency. Developers often need to generate barcodes that blend seamlessly into UI elements, video overlays, or printed materials without a solid background.
// Prompt: Provide example showing how to generate barcode image with transparent background for overlay on video streams.
// Tags: qr, barcode, transparent background, png, aspose.barcode, image generation, overlay

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a QR code with a transparent background and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory for the generated barcode image.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");

        // Ensure the output directory exists; create it if it does not.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full file path for the PNG image.
        string outputPath = Path.Combine(outputDir, "transparent_barcode.png");

        // Initialize the barcode generator for a QR code with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "OverlayText"))
        {
            // Set the background to transparent so the barcode can be overlaid on other media.
            generator.Parameters.BackColor = Color.Transparent;

            // Set the barcode (foreground) color to black.
            generator.Parameters.Barcode.BarColor = Color.Black;

            // Save the generated barcode as a PNG file, preserving transparency.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}