// Title: Generate Codablock-F barcode with custom dimensions and save as PNG
// Description: Demonstrates creating a Codablock‑F barcode with a 6‑pixel X‑dimension, an aspect ratio of 18, and a 1000‑character payload, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension, aspect ratio, and data length using the BarcodeGenerator and its Parameters API. Typical use cases include generating high‑density 2‑D barcodes for inventory, packaging, or document tracking. Developers often need to customize size and encoding settings to meet scanner specifications and visual design requirements.
// Prompt: Create a Codablock‑F barcode with XDimension 6 pixels, AspectRatio 18, 1000 characters, and save PNG.
// Tags: codablock-f,barcode,generation,xdimension,aspectratio,png,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codablock‑F barcode with custom dimensions and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Creates the barcode, configures parameters, saves the image, and writes the output path to console.
    /// </summary>
    static void Main()
    {
        // Define the full path where the PNG image will be saved.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CodablockF.png");

        // Generate a 1000‑character string consisting of repeated 'A' characters.
        string codeText = new string('A', 1000);

        // Initialize the barcode generator for Codablock‑F with the specified data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, codeText))
        {
            // Set the X‑dimension (module width) to 6 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 6f;

            // Set the aspect ratio for the Codablock‑F barcode to 18.
            generator.Parameters.Barcode.Codablock.AspectRatio = 18f;

            // Save the generated barcode as a PNG image to the output path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Codablock-F barcode saved to: {outputPath}");
    }
}