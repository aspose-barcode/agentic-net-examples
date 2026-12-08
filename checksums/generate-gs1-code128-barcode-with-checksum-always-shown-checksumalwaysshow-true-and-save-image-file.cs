// Title: Generate GS1 Code128 barcode with visible checksum
// Description: Demonstrates creating a GS1 Code128 barcode where the checksum is always displayed, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as ChecksumAlwaysShow using the BarcodeGenerator class. Typical use cases include producing machine-readable GS1-128 barcodes for inventory and logistics, where the checksum visibility is required for verification. Developers often need to set encoding types, customize parameters, and export the barcode to common image formats.
// Prompt: Generate a GS1 Code128 barcode with checksum always shown (ChecksumAlwaysShow = true) and save the image file.
// Tags: gs1code128, barcode generation, checksum, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Code128 barcode with the checksum always shown
/// and saves it as a PNG image file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Determine the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Create the output directory if it does not already exist.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "GS1Code128.png");

        // GS1 Code128 data; the parentheses denote Application Identifiers.
        string codeText = "(01)12345678901231";

        // Initialize the barcode generator with the desired symbology and data.
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1Code128, codeText))
        {
            // Ensure the checksum is always displayed in the generated barcode.
            generator.Parameters.Barcode.ChecksumAlwaysShow = true;

            // Save the barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}