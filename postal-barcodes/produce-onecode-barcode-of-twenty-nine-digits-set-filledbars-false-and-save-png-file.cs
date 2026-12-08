// Title: Generate a 29‑digit OneCode barcode with unfilled bars and save as PNG
// Description: Creates a OneCode barcode containing 29 digits, disables filled bars, and writes the image to a PNG file.
// Category-Description: This example demonstrates the Aspose.BarCode generation API for OneCode symbology. It uses the BarcodeGenerator class with EncodeTypes.OneCode to produce high‑density barcodes, a common requirement for inventory, tracking, and logistics applications. Developers often need to customize dimensions, bar appearance, and output formats such as PNG, JPEG, or SVG; this snippet shows how to configure those settings and save the result.
// Prompt: Produce a OneCode barcode of twenty‑nine digits, set FilledBars false, and save PNG file.
// Tags: onecode, barcode, generation, png, filledbars, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a 29‑digit OneCode barcode with empty bars and save it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output file.
    /// </summary>
    static void Main()
    {
        // Define the 29‑digit data string (second digit must be 0‑4 for a valid OneCode)
        string codeText = "12345678901234567890123456789";

        // Build the full path for the output PNG file in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "OneCode29Digits.png");

        // Create a BarcodeGenerator for OneCode symbology with the specified data
        using (var generator = new BarcodeGenerator(EncodeTypes.OneCode, codeText))
        {
            // Optional: adjust the X dimension (module width) and bar height in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.BarHeight.Pixels = 50;

            // Configure the barcode to render bars as empty (unfilled) shapes
            generator.Parameters.Barcode.FilledBars = false;

            // Save the generated barcode image as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"OneCode barcode saved to: {outputPath}");
    }
}