// Title: Generate a OneCode barcode with 31 digits and custom short bar height
// Description: Demonstrates creating a OneCode (postal) barcode containing a 31‑digit payload, setting the short bar height to 12 pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on postal symbologies. It showcases the use of BarcodeGenerator, EncodeTypes, and barcode parameter settings such as Postal.ShortBarHeight and XDimension. Developers working with postal barcodes often need to adjust visual properties for compliance and readability before exporting to common image formats like PNG.
// Prompt: Create a OneCode barcode of thirty‑one digits, adjust Postal.ShortBarHeight.Pixels 12, and export PNG.
// Tags: onecode, postal, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a OneCode barcode with a 31‑digit payload,
/// customizes the short bar height, and saves the image as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output directory, configures the barcode,
    /// and writes the PNG file to disk.
    /// </summary>
    static void Main()
    {
        // Determine the output folder relative to the current directory
        string outputDir = Path.Combine(Environment.CurrentDirectory, "Barcodes");

        // Ensure the output directory exists
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the generated PNG file
        string outputPath = Path.Combine(outputDir, "OneCode31Digits.png");

        // 31‑digit valid OneCode text (second digit 2 is within 0‑4)
        string codeText = "1234567890123456789012345678901";

        // Initialize the barcode generator with OneCode symbology and the payload
        using (var generator = new BarcodeGenerator(EncodeTypes.OneCode, codeText))
        {
            // Adjust short bar height for postal barcode (12 pixels)
            generator.Parameters.Barcode.Postal.ShortBarHeight.Pixels = 12;

            // Optional: increase XDimension for better visibility (4 pixels)
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"OneCode barcode saved to: {outputPath}");
    }
}