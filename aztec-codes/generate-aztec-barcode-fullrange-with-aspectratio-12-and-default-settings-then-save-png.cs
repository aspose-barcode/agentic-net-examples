// Title: Generate Aztec FullRange Barcode with Custom Aspect Ratio and Save as PNG
// Description: Demonstrates how to create an Aztec barcode using FullRange symbol mode, set an aspect ratio of 1.2, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It shows how to use the BarcodeGenerator class together with EncodeTypes.Aztec and the Aztec-specific parameters (SymbolMode and AspectRatio) to produce high‑density Aztec codes. Typical use cases include encoding large amounts of data in a compact square symbol for mobile tickets, boarding passes, or secure documents. Developers often need to adjust symbol mode and visual properties before rendering the barcode to an image format.
// Prompt: Generate Aztec barcode FullRange with AspectRatio 1.2 and default settings, then save PNG.
// Tags: aztec,barcode,generation,fullrange,aspectratio,png,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an Aztec barcode in FullRange mode,
/// applies a custom aspect ratio, and saves the image as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "AztecFullRange.png");

        // Create a BarcodeGenerator for Aztec symbology with sample text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "Sample Aztec FullRange"))
        {
            // Set the Aztec symbol mode to FullRange to allow the maximum data capacity.
            generator.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.FullRange;

            // Adjust the visual aspect ratio of the barcode (width/height).
            generator.Parameters.Barcode.Aztec.AspectRatio = 1.2f;

            // Render and save the barcode image as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}