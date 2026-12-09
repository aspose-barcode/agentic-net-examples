// Title: Generate Auto DotCode barcode and save as PNG
// Description: Creates an Auto DotCode barcode with a specific payload, row and column settings, and saves it as a PNG image file.
// Category-Description: This example demonstrates the use of Aspose.BarCode's generation API to produce a DotCode (Auto DotCode) symbology. It showcases the BarcodeGenerator class, EncodeTypes enumeration, and barcode parameter customization (rows and columns). Typical scenarios include encoding data for high‑density 2‑D barcodes in logistics, inventory, or tracking applications where developers need fine‑grained control over barcode dimensions.
// Prompt: Generate an Auto DotCode barcode with payload 'PayloadOne', rows 41, columns 80, and save PNG.
// Tags: dotcode, barcode, generation, png, aspose.barcode, encode-types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate an Auto DotCode barcode with custom dimensions and save it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodePayloadOne.png");

        // Initialize the barcode generator with DotCode symbology and the desired payload.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.DotCode, "PayloadOne"))
        {
            // Set the number of rows for the DotCode matrix.
            gen.Parameters.Barcode.DotCode.Rows = 41;

            // Set the number of columns for the DotCode matrix.
            gen.Parameters.Barcode.DotCode.Columns = 80;

            // Save the generated barcode image as a PNG file to the specified path.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}