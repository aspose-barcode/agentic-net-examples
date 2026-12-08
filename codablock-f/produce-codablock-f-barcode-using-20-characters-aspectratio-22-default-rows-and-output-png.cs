// Title: Generate Codablock‑F Barcode and Save as PNG
// Description: Demonstrates how to create a Codablock‑F barcode with 20 characters, set an aspect ratio of 22, and save the result as a PNG image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce a Codablock‑F symbology image. Typical scenarios include generating machine‑readable labels for inventory, shipping, or tracking systems where high data density is required. Developers often need to adjust visual parameters such as aspect ratio or module size before exporting the barcode to common image formats.
// Prompt: Produce a Codablock‑F barcode using 20 characters, AspectRatio 22, default rows, and output PNG.
// Tags: codablock-f, barcode-generation, png, aspose.barcode, aspose.barcode.generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Codablock‑F barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a barcode with specific settings and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the barcode text (exactly 20 characters as required)
        string codeText = "12345678901234567890";

        // Build the full output path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CodablockF.png");

        // Initialize the generator with Codablock‑F symbology and the provided text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, codeText))
        {
            // Optional: set the module (pixel) size for better visual clarity
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Set the aspect ratio to 22 as specified
            generator.Parameters.Barcode.Codablock.AspectRatio = 22f;

            // Rows = 0 (default) means the library will automatically determine the optimal row count
            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"Codablock-F barcode saved to: {outputPath}");
    }
}