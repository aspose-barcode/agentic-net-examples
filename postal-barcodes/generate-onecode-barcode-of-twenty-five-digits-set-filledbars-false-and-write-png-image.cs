// Title: Generate OneCode barcode with unfilled bars and save as PNG
// Description: Creates a 25‑digit OneCode barcode, disables bar filling, and writes the image to a PNG file.
// Category-Description: This example demonstrates how to use Aspose.BarCode to generate a OneCode (GS1 DataBar) barcode. It showcases the BarcodeGenerator class with EncodeTypes.OneCode, configuring barcode parameters such as FilledBars, and saving the result in PNG format. Developers working with barcode generation for packaging, inventory, or retail can use similar patterns to customize symbology appearance and output image types.
// Prompt: Generate a OneCode barcode of twenty‑five digits, set FilledBars false, and write PNG image.
// Tags: onecode, barcode, generation, png, filledbars, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a OneCode barcode with unfilled bars and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "OneCode25Digits.png");

        // 25‑digit OneCode barcode value (second digit must be 0‑4 as required by the symbology).
        string codeText = "1234567890123456789012345";

        // Create a barcode generator for OneCode with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.OneCode, codeText))
        {
            // Configure the barcode to use empty (unfilled) bars.
            generator.Parameters.Barcode.FilledBars = false;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"OneCode barcode saved to: {outputPath}");
    }
}