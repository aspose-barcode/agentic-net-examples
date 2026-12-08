// Title: Generate Code128 Barcode with Forced Checksum and Save as PNG
// Description: This example creates a Code128 barcode, forces the checksum to be included, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for Code128 symbology, focusing on checksum control. It uses the BarcodeGenerator class with EncodeTypes.Code128 and the IsChecksumEnabled property (EnableChecksum.Yes). Typical use cases include creating machine‑readable labels where checksum validation is required. Developers often need to generate barcodes programmatically and control checksum inclusion for compliance with scanning standards.
// Prompt: Generate a Code128 barcode with checksum forced on using EnableChecksum.Yes and save the image file.
// Tags: code128, checksum, barcode generation, png, aspose.barcode, enablechecksum, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with checksum enabled and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Create the output directory if it does not already exist.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full file path for the resulting PNG image.
        string outputPath = Path.Combine(outputDir, "Code128.png");

        // Initialize the barcode generator for Code128 symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456789"))
        {
            // Force the checksum to be included in the generated barcode.
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}