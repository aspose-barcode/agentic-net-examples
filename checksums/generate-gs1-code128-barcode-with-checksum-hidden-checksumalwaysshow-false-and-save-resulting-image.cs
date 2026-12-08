// Title: Generate GS1 Code128 Barcode with Hidden Checksum
// Description: Creates a GS1 Code128 barcode, hides the checksum, and saves it as a PNG image.
// Category-Description: This example demonstrates the use of Aspose.BarCode's generation API to produce GS1 Code128 barcodes. It showcases the BarcodeGenerator class, EncodeTypes enumeration, and barcode parameters such as ChecksumAlwaysShow. Typical scenarios include creating barcodes for product labeling, inventory tracking, and shipping documentation where checksum visibility may be suppressed. Developers often need to customize barcode appearance and export formats using this API.
// Prompt: Generate a GS1 Code128 barcode with checksum hidden (ChecksumAlwaysShow = false) and save the resulting image.
// Tags: gs1, code128, barcode, generation, checksum, hidden, png, aspose.barcode, aspose.barcode.generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a GS1 Code128 barcode with the checksum hidden
/// and save it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Code128.png");

        // Initialize the barcode generator with GS1 Code128 symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1Code128, "(02)04006664241007(37)1"))
        {
            // Hide the checksum in the generated barcode.
            generator.Parameters.Barcode.ChecksumAlwaysShow = false;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}