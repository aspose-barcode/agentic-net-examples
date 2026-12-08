// Title: Generate Codablock‑F barcode and save as PNG
// Description: This example creates a Codablock‑F barcode with a custom X‑dimension and aspect ratio, encodes 500 characters, and saves the image as a PNG file.
// Category-Description: Aspose.BarCode barcode generation examples – demonstrates how to configure Codablock‑F parameters such as XDimension, AspectRatio, and code length, then export the result to PNG. Covers the BarcodeGenerator class, EncodeTypes enumeration, and BarCodeImageFormat, useful for developers needing high‑density 2‑D barcodes in .NET applications.
// Prompt: Generate a Codablock‑F barcode with XDimension 8 pixels, AspectRatio 35, 500 characters, and export PNG.
// Tags: codablock-f, barcode generation, png, xdimension, aspectratio, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a Codablock‑F barcode with specific dimensions,
/// encoding a 500‑character string, and saving the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its parameters,
    /// saves it to disk, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CodablockF.png");

        // Generate a 500‑character string consisting of repeated 'A' characters.
        string codeText = new string('A', 500);

        // Initialize the barcode generator for Codablock‑F with the prepared text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, codeText))
        {
            // Set the X‑dimension (module width) to 8 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 8;

            // Configure the aspect ratio specific to Codablock‑F.
            generator.Parameters.Barcode.Codablock.AspectRatio = 35f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}