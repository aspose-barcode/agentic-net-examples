// Title: Generate MacroPdf417 Barcode and Save as PNG
// Description: Creates a Macro PDF417 barcode with specific macro parameters and saves it as a PNG image.
// Category-Description: This example demonstrates how to use Aspose.BarCode to generate a MacroPdf417 barcode, configure its macro metadata (FileID, SegmentID, SegmentsCount), and export the result as a PNG file. It showcases the BarcodeGenerator class and related parameter settings, useful for developers needing to create segmented PDF417 barcodes for document tracking or batch processing.
// Prompt: Generate a MacroPdf417 PNG with MacroPdf417FileID 10, MacroPdf417SegmentID zero and MacroPdf417SegmentsCount two.
// Tags: macro pdf417, barcode generation, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a MacroPdf417 barcode with specific macro metadata
/// and saving it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, configures the barcode,
    /// and writes the PNG file to disk.
    /// </summary>
    static void Main()
    {
        // Determine the output folder relative to the current working directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");

        // Ensure the output directory exists
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the generated PNG file
        string outputPath = Path.Combine(outputDir, "MacroPdf417.png");

        // Initialize the barcode generator for MacroPdf417 symbology with sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.MacroPdf417, "Sample"))
        {
            // Configure Macro PDF417 specific metadata
            generator.Parameters.Barcode.Pdf417.MacroPdf417FileID = 10;      // Identifier for the whole macro file
            generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentID = 0;   // Index of this segment
            generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentsCount = 2; // Total number of segments

            // Optional: set the module (pixel) size for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"MacroPdf417 barcode saved to: {outputPath}");
    }
}