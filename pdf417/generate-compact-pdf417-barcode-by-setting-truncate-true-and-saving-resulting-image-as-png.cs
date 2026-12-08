// Title: Generate Compact PDF417 Barcode and Save as PNG
// Description: Demonstrates how to create a compact PDF417 barcode by enabling truncation and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator with PDF417 symbology. It shows how to configure barcode parameters such as Truncate for compact encoding, a common requirement when minimizing barcode size for limited space. Developers working with barcode creation, especially PDF417, can reference this pattern for generating images in various formats.
// Prompt: Generate a Compact PDF417 barcode by setting Truncate true and saving the resulting image as PNG.
// Tags: pdf417, compact, truncate, barcode generation, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a compact PDF417 barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, generates the barcode, and writes the file path to console.
    /// </summary>
    static void Main()
    {
        // Determine the output directory path relative to the current working directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists; create it if it does not
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full file path for the resulting PNG image
        string outputPath = Path.Combine(outputDir, "CompactPdf417.png");

        // Initialize the barcode generator with PDF417 symbology and sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample Text"))
        {
            // Enable compact mode by truncating the barcode data
            generator.Parameters.Barcode.Pdf417.Truncate = true;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Compact PDF417 barcode saved to: {outputPath}");
    }
}