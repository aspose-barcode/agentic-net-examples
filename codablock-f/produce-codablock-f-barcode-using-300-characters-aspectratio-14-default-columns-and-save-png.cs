// Title: Generate a Codablock‑F barcode with 300 characters and custom aspect ratio
// Description: Demonstrates creating a Codablock‑F barcode containing 300 characters, setting an aspect ratio of 14, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as X‑Dimension and aspect ratio using the BarcodeGenerator class. Typical use cases include generating high‑density 2‑D barcodes for inventory, packaging, or document tracking. Developers often need to customize size, encoding, and output format when integrating barcode creation into .NET applications.
// Prompt: Produce a Codablock‑F barcode using 300 characters, AspectRatio 14, default columns, and save PNG.
// Tags: codablock-f, barcode generation, png output, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Codablock‑F barcode with specific settings and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the output directory, configures the barcode generator,
    /// and writes the resulting image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Generate a string of 300 'A' characters to encode in the barcode.
        string codeText = new string('A', 300);
        // Build the full path for the PNG file to be saved.
        string outputPath = Path.Combine(outputDir, "CodablockF.png");

        // Initialize the barcode generator with Codablock‑F symbology and the data to encode.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, codeText))
        {
            // Set the X‑Dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            // Configure the aspect ratio of the Codablock‑F barcode to 14.
            generator.Parameters.Barcode.Codablock.AspectRatio = 14;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Codablock-F barcode saved to: {outputPath}");
    }
}