// Title: Generate Codablock‑F barcode with custom dimensions and save as PNG
// Description: Demonstrates creating a Codablock‑F barcode with a 9‑pixel X‑dimension, an aspect ratio of 40, and a 200‑character payload, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension and aspect ratio for two‑dimensional symbologies. It uses the BarcodeGenerator class together with EncodeTypes and BarCodeImageFormat to produce image files. Developers often need to customize size and layout of barcodes for printing or embedding in documents, and this snippet shows the typical steps.
// Prompt: Generate a Codablock‑F barcode with XDimension 9 pixels, AspectRatio 40, 200 characters, and save PNG.
// Tags: codablock-f, barcode generation, xdimension, aspectratio, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codablock‑F barcode with specific dimensions and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its parameters, saves the image, and writes the output path to console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CodablockF.png");

        // Create a 200‑character string consisting of repeated 'A' characters
        string codeText = new string('A', 200); // 200 characters

        // Initialize the barcode generator for Codablock‑F with the specified data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, codeText))
        {
            // Set the X‑dimension (module width) to 9 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 9f;

            // Configure the aspect ratio for the Codablock‑F symbology
            generator.Parameters.Barcode.Codablock.AspectRatio = 40f;

            // Save the generated barcode as a PNG image to the output path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Codablock-F barcode saved to: {outputPath}");
    }
}