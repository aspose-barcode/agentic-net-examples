// Title: Generate Macro PDF417 barcode and save as PNG
// Description: Demonstrates creating a Macro PDF417 barcode, configuring macro identifiers, and exporting the result to a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on PDF417 symbology with macro support. It showcases the use of BarcodeGenerator, EncodeTypes, and PDF417 macro parameters (MacroPdf417FileID, MacroPdf417SegmentID, MacroPdf417SegmentsCount) to produce segmented barcodes, a common requirement for large data encoding in logistics and document management systems.
// Prompt: Generate a Macro PDF417 barcode, set MacroPdf417FileID, MacroPdf417SegmentID, and MacroPdf417SegmentsCount, then save PNG.
// Tags: pdf417, macro, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Macro PDF417 barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures macro settings, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "MacroPdf417.png");

        // Initialize the barcode generator for Macro PDF417 symbology with sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.MacroPdf417, "Sample Macro PDF417"))
        {
            // Set the X-dimension (module width) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure macro-specific properties:
            // - File ID uniquely identifies the macro PDF417 file.
            // - Segment ID indicates the position of this segment within the macro sequence.
            // - Segments Count specifies the total number of segments in the macro.
            generator.Parameters.Barcode.Pdf417.MacroPdf417FileID = 12345678;
            generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentID = 1;
            generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentsCount = 3;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Macro PDF417 barcode saved to: {outputPath}");
    }
}