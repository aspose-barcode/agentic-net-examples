// Title: Generate Codablock‑F Barcode with Default Layout and Save as PNG
// Description: Demonstrates creating a Codablock‑F barcode with a 100‑character payload, setting an aspect ratio of 16, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.CodablockF. Typical use cases include generating high‑density 2‑D barcodes for packaging, inventory, or document tracking. Developers often need to configure barcode parameters such as aspect ratio, payload length, and output format before saving the image.
// Prompt: Create a Codablock‑F barcode with default layout, 100‑character payload, AspectRatio 16, and save PNG.
// Tags: codablock-f, barcode generation, png, aspectratio, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Codablock‑F barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Prepare a 100‑character payload consisting of repeated 'A' characters.
        string payload = new string('A', 100);

        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CodablockF.png");

        // Initialize the barcode generator with Codablock‑F symbology and the payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, payload))
        {
            // Configure the barcode's aspect ratio to 16 (default layout is used).
            generator.Parameters.Barcode.Codablock.AspectRatio = 16;

            // Render and save the barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Codablock-F barcode saved to: {outputPath}");
    }
}