// Title: Generate Code39Extended Barcode with Custom Wide/Narrow Ratio and Filled Bars
// Description: This example creates a Code39 Full ASCII (extended) barcode, sets the wide-to-narrow ratio to 12, enables filled bars, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class with EncodeTypes.Code39FullASCII. Typical scenarios include creating high‑density Code39 barcodes for inventory, shipping, or asset tracking where custom visual properties such as wide/narrow ratio and filled bars are required. Developers often need to adjust these parameters and export the result to common image formats like PNG.
// Prompt: Generate a Code39Extended barcode, set WideNarrowRatio 12, enable FilledBars, and write PNG.
// Tags: code39, barcode, generation, png, aspose.barcode, wide-narrow-ratio, filledbars

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code39 Full ASCII (extended) barcode,
/// configures visual properties, and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code39FullASCII.png");

        // Initialize the barcode generator for Code39 Full ASCII (extended) with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, "ASPOSE"))
        {
            // Configure the wide-to-narrow bar ratio to 12 for higher density.
            generator.Parameters.Barcode.WideNarrowRatio = 12;

            // Ensure that bars are rendered as filled (solid) shapes.
            generator.Parameters.Barcode.FilledBars = true;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}