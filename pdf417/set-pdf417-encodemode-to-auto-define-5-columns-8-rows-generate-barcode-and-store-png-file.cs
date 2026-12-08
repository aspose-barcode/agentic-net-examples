// Title: Generate PDF417 Barcode with Auto EncodeMode, 5 Columns, 8 Rows and Save as PNG
// Description: This example demonstrates how to create a PDF417 barcode using Aspose.BarCode, set the encode mode to Auto, configure the matrix size to 5 columns and 8 rows, and save the result as a PNG image.
// Category-Description: Aspose.BarCode barcode generation – PDF417 symbology. Shows how to use BarcodeGenerator, set Pdf417EncodeMode, and adjust layout parameters (columns, rows) before saving. Useful for developers needing to produce PDF417 barcodes for documents, tickets, or inventory labels, covering typical use cases like custom matrix sizing and image export.
// Prompt: Set PDF417 EncodeMode to Auto, define 5 columns, 8 rows, generate barcode, and store PNG file.
// Tags: pdf417, barcode, generation, encode-mode, auto, columns, rows, png, aspnet, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates PDF417 barcode generation with specific layout settings using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a PDF417 barcode, configures its matrix,
    /// and saves the image as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Pdf417_Auto_5x8.png");

        // Initialize the barcode generator with PDF417 symbology and sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample Text"))
        {
            // Set the encode mode to Auto, allowing the library to choose the optimal mode.
            generator.Parameters.Barcode.Pdf417.EncodeMode = Pdf417EncodeMode.Auto;

            // Configure the barcode matrix: 5 columns and 8 rows.
            generator.Parameters.Barcode.Pdf417.Columns = 5;
            generator.Parameters.Barcode.Pdf417.Rows = 8;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}