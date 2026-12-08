// Title: Generate OneCode barcode with 29 digits and custom XDimension
// Description: Creates a OneCode barcode containing 29 numeric characters, sets the X-dimension to 3 pixels, and saves the image as a PNG file.
// Category-Description: This example demonstrates basic barcode generation using Aspose.BarCode. It showcases the BarcodeGenerator class with EncodeTypes.OneCode, configuring barcode parameters such as XDimension, and exporting the result with BarCodeImageFormat. Typical scenarios include creating machine‑readable identifiers for packaging, inventory, or tracking systems where developers need quick, programmatic barcode creation.
// Prompt: Produce a OneCode barcode of twenty‑nine digits, adjust XDimension.Pixels to 3, and save PNG.
// Tags: onecode, barcode-generation, png, xdimension, aspose.barcode, encode-types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a OneCode barcode with 29 digits, custom X‑dimension, and saving as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its size, saves the image, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Define output directory in the temporary folder and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "OneCodeExample");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "OneCode29Digits.png");

        // The 29‑digit numeric data to encode
        string codeText = "12345678901234567890123456789";

        // Initialize the generator with OneCode symbology and the data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.OneCode, codeText))
        {
            // Set the X‑dimension (module width) to 3 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 3;

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"OneCode barcode saved to: {outputPath}");
    }
}