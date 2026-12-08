// Title: Generate ITF-14 barcode with BarOut frame and save as PNG
// Description: Demonstrates creating an ITF‑14 barcode with a BarOut border style using Aspose.BarCode and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.ITF14, configure the ITF14BorderType, and export the image via BarCodeImageFormat. Typical use cases include product packaging, shipping labels, and inventory tracking where ITF‑14 barcodes are required. Developers often need to customize dimensions, borders, and output formats for integration into automated printing workflows.
// Prompt: Generate ITF‑14 barcode with frame style ITF14BorderType.BarOut and save PNG image.
// Tags: itf-14, barcode, generation, png, aspose.barcode, border, frame

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an ITF‑14 barcode with a BarOut border and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF14_BarOut.png");

        // Initialize the barcode generator with ITF‑14 symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
        {
            // Set the frame style to BarOut (border drawn outside the barcode).
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.BarOut;

            // Optionally increase the X dimension for better visual clarity.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"ITF-14 barcode saved to: {outputPath}");
    }
}