// Title: Generate Macro PDF417 Barcode and Save as PNG
// Description: Demonstrates how to create a Macro PDF417 barcode, set its file and segment identifiers, and export the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.MacroPdf417. It shows how to configure PDF417 macro parameters such as MacroPdf417FileID and MacroPdf417SegmentID, which are essential for splitting large data across multiple barcode symbols. Developers working with high-capacity barcodes can reference this pattern for creating segmented PDF417 symbols and saving them in common image formats.
// Prompt: Generate a Macro PDF417 barcode, set MacroPdf417FileID and MacroPdf417SegmentID, then output PNG image.
// Tags: macro pdf417, barcode generation, png, aspose.barcode, pdf417

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Macro PDF417 barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working directory.
        string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists; create it if it does not.
        if (!Directory.Exists(outputDirectory))
        {
            Directory.CreateDirectory(outputDirectory);
        }

        // Build the full file path for the resulting PNG image.
        string outputPath = Path.Combine(outputDirectory, "MacroPdf417.png");

        // Initialize the barcode generator for the MacroPdf417 symbology with sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.MacroPdf417, "Sample Macro PDF417"))
        {
            // Set the X-dimension (module width) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure macro-specific identifiers.
            generator.Parameters.Barcode.Pdf417.MacroPdf417FileID = 12345678;   // Unique file identifier.
            generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentID = 12;     // Segment number within the file.

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Macro PDF417 barcode saved to: {outputPath}");
    }
}