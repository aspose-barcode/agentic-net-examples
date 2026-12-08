// Title: Generate OneCode barcode with 29 digits and save as PNG
// Description: This example creates a OneCode barcode containing a 29‑digit numeric string and writes it to a PNG image file.
// Category-Description: Demonstrates basic barcode generation using Aspose.BarCode. It focuses on the BarcodeGenerator class with EncodeTypes.OneCode, showing how to set barcode dimensions and export to PNG. Useful for developers needing quick creation of OneCode symbols for inventory, tracking, or labeling scenarios.
// Prompt: Produce a OneCode barcode with twenty‑nine digits and write the PNG file.
// Tags: onecode, barcode, generation, png, aspose.barcode, encode-types, dimensions

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a OneCode barcode with 29 digits and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "OneCode29Digits.png");

        // Define the 29‑digit numeric string to encode
        string codeText = "12345678901234567890123456789";

        // Initialize the barcode generator with OneCode symbology and the specified text
        using (var generator = new BarcodeGenerator(EncodeTypes.OneCode, codeText))
        {
            // Set the X dimension (module width) to 4 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Set the barcode height to 50 pixels
            generator.Parameters.Barcode.BarHeight.Pixels = 50;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"OneCode barcode saved to: {outputPath}");
    }
}