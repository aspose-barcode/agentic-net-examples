// Title: Generate PDF417 barcode with custom dimensions and export as PNG
// Description: This example creates a PDF417 barcode with 8 columns, 12 rows, and an aspect ratio of 4, then saves it as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class with EncodeTypes.Pdf417. Typical scenarios include creating high‑density 2‑D barcodes for inventory, shipping, or document tracking, where developers need to control layout parameters such as columns, rows, and aspect ratio before exporting to common image formats like PNG.
// Prompt: Generate a PDF417 barcode with 8 columns, 12 rows, aspect ratio 4, and export PNG.
// Tags: pdf417, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Sample program that generates a PDF417 barcode with specific layout settings
/// and saves it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Pdf417_8x12_AR4.png");

        // Initialize the barcode generator for PDF417 symbology with sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "SampleCodeText"))
        {
            // Set the X-dimension (module width) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure PDF417-specific parameters: columns, rows, and aspect ratio.
            generator.Parameters.Barcode.Pdf417.Columns = 8;
            generator.Parameters.Barcode.Pdf417.Rows = 12;
            generator.Parameters.Barcode.Pdf417.AspectRatio = 4;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}