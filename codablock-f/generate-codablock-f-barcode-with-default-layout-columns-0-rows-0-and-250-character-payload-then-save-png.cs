// Title: Generate Codablock‑F barcode and save as PNG
// Description: Creates a Codablock‑F barcode with a 250‑character payload using the default layout (0 columns, 0 rows) and saves it as a PNG image.
// Category-Description: This example demonstrates the Aspose.BarCode generation API for creating 2‑D barcodes. It uses the EncodeTypes.CodablockF symbology with the BarcodeGenerator class, a common scenario for encoding large text blocks in shipping, inventory, or document management systems. Developers often need to adjust parameters such as X‑dimension and output format, then persist the barcode to an image file.
// Prompt: Generate a Codablock‑F barcode with default layout (Columns 0, Rows 0) and a 250‑character payload, then save PNG.
// Tags: codablock-f, barcode, generation, png, aspose.barcode, encode-types, image-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates how to generate a Codablock‑F barcode with a 250‑character payload
/// and save it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, saves it, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CodablockF.png");

        // Create a payload consisting of 250 repeated 'A' characters.
        string payload = new string('A', 250);

        // Initialize the barcode generator with Codablock‑F symbology and the payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, payload))
        {
            // Set the X‑dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine("Barcode saved to " + outputPath);
    }
}