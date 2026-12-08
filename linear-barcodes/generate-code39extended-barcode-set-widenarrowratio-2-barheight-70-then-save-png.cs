// Title: Generate Code39Extended Barcode and Save as PNG
// Description: This example creates a Code39Extended (full ASCII) barcode with a wide‑narrow ratio of 2 and a bar height of 70 points, then saves it as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class. It covers setting barcode parameters such as EncodeTypes, WideNarrowRatio, and BarHeight, and saving the result in a common image format (PNG). Developers creating product labels, inventory tags, or any printable identifiers often need to programmatically generate barcodes with specific visual characteristics.
// Prompt: Generate a Code39Extended barcode, set WideNarrowRatio 2, BarHeight 70, then save PNG.
// Tags: code39, barcode, generation, png, aspose.barcode, encode-types, wide-narrow-ratio

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code39Extended barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures its appearance, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code39.png");

        // Initialize the barcode generator with Code39FullASCII (Code39Extended) symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, "Sample123"))
        {
            // Set the wide-to-narrow bar ratio to 2 (default is 3).
            generator.Parameters.Barcode.WideNarrowRatio = 2;

            // Set the bar height to 70 points.
            generator.Parameters.Barcode.BarHeight.Point = 70f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}