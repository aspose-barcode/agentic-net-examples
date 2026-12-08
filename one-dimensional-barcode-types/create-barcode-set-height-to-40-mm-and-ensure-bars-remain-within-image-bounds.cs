// Title: Generate Code128 barcode with custom height and no padding
// Description: Demonstrates creating a Code128 barcode, setting its bar height to 40 mm, and configuring image dimensions so the bars stay within the image bounds.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to control barcode size, image height, and padding using the BarcodeGenerator class. Developers often need to produce barcodes that fit precisely within a predefined image size for printing or UI display, and this snippet shows the typical API usage for setting AutoSizeMode, bar height, image height, and padding.
// Prompt: Create a barcode, set Height to 40 mm, and ensure bars remain within image bounds.
// Tags: code128, barcode generation, height, padding, image bounds, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with a specific bar height and no padding,
/// ensuring the barcode fits within the image bounds.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures dimensions, saves as PNG, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated barcode image
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Initialize the barcode generator for Code128 with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ASPOSE"))
        {
            // Disable automatic sizing to allow manual dimension control
            generator.Parameters.AutoSizeMode = AutoSizeMode.None;

            // Set the bar height to 40 mm
            generator.Parameters.Barcode.BarHeight.Millimeters = 40f;

            // Set the overall image height to 50 mm to keep bars within bounds
            generator.Parameters.ImageHeight.Millimeters = 50f;

            // Remove all padding so the barcode occupies the full image width
            generator.Parameters.Barcode.Padding.Left.Millimeters = 0f;
            generator.Parameters.Barcode.Padding.Right.Millimeters = 0f;
            generator.Parameters.Barcode.Padding.Top.Millimeters = 0f;
            generator.Parameters.Barcode.Padding.Bottom.Millimeters = 0f;

            // Save the barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}