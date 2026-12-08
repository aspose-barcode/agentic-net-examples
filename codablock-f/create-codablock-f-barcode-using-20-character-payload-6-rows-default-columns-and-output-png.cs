// Title: Generate Codablock‑F Barcode and Save as PNG
// Description: Demonstrates creating a Codablock‑F barcode with a 20‑character payload, configuring rows, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.CodablockF. Typical use cases include encoding alphanumeric data in a compact matrix format for inventory, shipping, or document tracking. Developers often need to set barcode dimensions, such as rows or columns, and export the result to common image formats like PNG.
// Prompt: Create a Codablock‑F barcode using a 20‑character payload, 6 rows, default columns, and output PNG.
// Tags: codablock-f, barcode generation, png output, aspose.barcode, encode types, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an entry point that generates a Codablock‑F barcode and writes it to a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Creates a BarcodeGenerator with a 20‑character payload, configures rows, and saves the barcode image.
    /// </summary>
    static void Main()
    {
        // Define a 20‑character payload for the barcode.
        string payload = "12345678901234567890";

        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CodablockF.png");

        // Initialize the barcode generator for Codablock‑F using the payload.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.CodablockF, payload))
        {
            // Set the number of rows to 6; columns remain default (auto‑calculated).
            gen.Parameters.Barcode.Codablock.Rows = 6;

            // Optionally define the module size (pixel width of a single barcode element).
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode as a PNG image to the specified path.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Codablock-F barcode saved to: {outputPath}");
    }
}