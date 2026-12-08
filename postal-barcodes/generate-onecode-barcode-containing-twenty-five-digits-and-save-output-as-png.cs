// Title: Generate a OneCode barcode with 25 digits and save as PNG
// Description: Demonstrates creating a OneCode (GS1 DataBar) barcode containing exactly twenty‑five numeric characters and exporting it to a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of the BarcodeGenerator class with EncodeTypes.OneCode. Typical scenarios include encoding numeric data for inventory, shipping, or tracking systems where a fixed‑length OneCode symbol is required. Developers often need to configure dimensions such as X‑dimension and bar height before saving the image in a desired format.
// Prompt: Generate a OneCode barcode containing twenty‑five digits and save the output as PNG.
// Tags: onecode, barcode, generation, png, aspnet, aspose.barcode, encode-types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a OneCode barcode with 25 digits and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its size, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputFile = Path.Combine(Environment.CurrentDirectory, "OneCode25Digits.png");

        // Define the barcode text: exactly 25 numeric characters
        string codeText = "1234567890123456789012345"; // 25 digits, second digit within 0-4

        // Initialize the barcode generator with OneCode symbology and the specified text
        using (var generator = new BarcodeGenerator(EncodeTypes.OneCode, codeText))
        {
            // Set the X-dimension (module width) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Set the bar height in pixels
            generator.Parameters.Barcode.BarHeight.Pixels = 50;

            // Save the generated barcode as a PNG image
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"OneCode barcode saved to: {outputFile}");
    }
}