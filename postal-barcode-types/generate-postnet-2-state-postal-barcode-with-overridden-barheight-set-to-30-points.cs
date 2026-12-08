// Title: Generate Postnet 2‑state barcode with custom bar height
// Description: Demonstrates creating a Postnet 2‑state postal barcode and overriding the bar height to 30 points.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to configure barcode parameters such as bar height for postal symbologies. It uses the BarcodeGenerator class with EncodeTypes.Postnet to produce a PNG image. Developers often need to customize visual properties of barcodes for printing or integration into documents, and this snippet illustrates the typical workflow.
// Prompt: Generate a Postnet 2‑state postal barcode with overridden BarHeight set to 30 points.
// Tags: postnet, barcode, generation, barheight, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Postnet 2‑state barcode with a custom bar height.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the output directory, generates the barcode, saves it as PNG, and writes the file path to console.
    /// </summary>
    static void Main()
    {
        // Determine temporary output directory and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "PostnetBarcodeExample");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "PostnetBarcode.png");

        // Initialize the barcode generator for Postnet symbology with sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Postnet, "123456"))
        {
            // Override the default bar height to 30 points
            generator.Parameters.Barcode.BarHeight.Point = 30f;

            // Save the generated barcode image to the specified path in PNG format
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Postnet barcode saved to: {outputPath}");
    }
}