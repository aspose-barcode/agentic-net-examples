// Title: Generate GS1 Micro PDF417 Barcode with Linked Mode and Save as PNG
// Description: Demonstrates how to create a GS1 Micro PDF417 barcode with linked mode enabled using Aspose.BarCode, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on GS1 Micro PDF417 symbology. It shows how to configure barcode parameters such as X-dimension, column count, and linked mode via the BarcodeGenerator and its Parameters API. Developers creating GS1-compliant barcodes for packaging, logistics, or inventory systems can use this pattern to produce high-resolution PNG images.
// Prompt: Create a GS1 Micro PDF417 barcode with linked mode enabled, then generate and save PNG image.
// Tags: gs1 micro pdf417, linked mode, barcode generation, png output, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Program demonstrating GS1 Micro PDF417 barcode generation with linked mode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1MicroPdf417_Linked.png");

        // Initialize the barcode generator with GS1 Micro PDF417 symbology and the data string.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1MicroPdf417, "(01)12345678901231(240)ABCD123456789012345"))
        {
            // Set visual parameters: X-dimension (pixel size) and number of columns.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.Pdf417.Columns = 4;

            // Enable linked mode for the PDF417 barcode.
            generator.Parameters.Barcode.Pdf417.IsLinked = true;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine("Barcode saved to: " + outputPath);
    }
}