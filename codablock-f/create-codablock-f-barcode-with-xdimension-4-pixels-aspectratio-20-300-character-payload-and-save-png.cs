// Title: Generate a Codablock‑F barcode with custom dimensions and save PNG
// Description: Demonstrates creating a Codablock‑F barcode with a 300‑character payload, setting XDimension to 4 pixels and AspectRatio to 20, then saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension and aspect ratio using the BarcodeGenerator class. Typical use cases include generating high‑density 2‑D barcodes for packaging, inventory, or document tracking. Developers often need to customize size and layout before exporting to common image formats.
// Prompt: Create a Codablock‑F barcode with XDimension 4 pixels, AspectRatio 20, 300‑character payload, and save PNG.
// Tags: codablock-f, barcode generation, xdimension, aspectratio, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Program entry point for generating a Codablock‑F barcode.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a Codablock‑F barcode with custom XDimension and AspectRatio, then saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Prepare a 300‑character payload consisting of repeated 'A' characters
        string payload = new string('A', 300);

        // Define the output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "CodablockF.png");

        // Create a BarcodeGenerator for Codablock‑F using the payload
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, payload))
        {
            // Set the XDimension (module width) to 4 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Set the aspect ratio for Codablock‑F to 20
            generator.Parameters.Barcode.Codablock.AspectRatio = 20f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Codablock‑F barcode saved to: {outputPath}");
    }
}