// Title: Generate GS1 Code128 Barcode with Checksum and Save as PNG
// Description: This example creates a GS1 Code128 barcode, enables the checksum, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for GS1 Code128 symbology. It uses BarcodeGenerator, EncodeTypes, and barcode parameters such as IsChecksumEnabled. Typical use cases include creating product identification barcodes for retail, logistics, and inventory systems where GS1 standards are required.
// Prompt: Generate a GS1 Code128 barcode with checksum enabled via EnableChecksum.Yes and save the output image.
// Tags: gs1code128,barcode,generation,checksum,aspnet,aspose.barcode,png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Code128 barcode with checksum enabled and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Code128.png");

        // Create a BarcodeGenerator for GS1 Code128 with the sample data string.
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1Code128, "(01)12345678901231"))
        {
            // Enable checksum calculation for the barcode.
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"GS1 Code128 barcode saved to: {outputPath}");
    }
}