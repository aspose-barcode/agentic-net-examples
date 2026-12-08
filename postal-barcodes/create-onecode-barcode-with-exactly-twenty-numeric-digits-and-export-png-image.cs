// Title: Generate a OneCode barcode with 20 numeric digits and save as PNG
// Description: This example creates a OneCode barcode containing exactly twenty numeric characters and exports it to a PNG image file.
// Category-Description: Demonstrates the use of Aspose.BarCode's generation API to produce OneCode symbology barcodes. It showcases the BarcodeGenerator class with EncodeTypes.OneCode, configuring barcode dimensions, and saving the result in PNG format. Developers working on product labeling, inventory tracking, or custom data encoding often need to generate OneCode barcodes programmatically.
// Prompt: Create a OneCode barcode with exactly twenty numeric digits and export the PNG image.
// Tags: onecode, barcode, generation, png, aspose.barcode, encode-types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates creating a OneCode barcode with twenty digits and saving it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that builds the barcode, configures parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file
        string outputFile = Path.Combine(Environment.CurrentDirectory, "OneCode20Digits.png");

        // Ensure the output directory exists; create it if necessary
        string outputDir = Path.GetDirectoryName(outputFile);
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // 20‑digit OneCode value (second digit 2 is within 0‑4 as required by the symbology)
        string codeText = "12345678901234567890";

        // Initialize the barcode generator for OneCode symbology with the specified text
        using (var generator = new BarcodeGenerator(EncodeTypes.OneCode, codeText))
        {
            // Set the X dimension (module width) to 4 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Set the barcode height to 50 pixels
            generator.Parameters.Barcode.BarHeight.Pixels = 50;

            // Save the generated barcode as a PNG image
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"OneCode barcode saved to: {outputFile}");
    }
}