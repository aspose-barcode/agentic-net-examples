// Title: Generate Codablock‑F Barcode and Save as PNG
// Description: This example creates a Codablock‑F barcode containing 20 characters, configures 20 columns with automatic row calculation, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class with EncodeTypes.CodablockF. Typical for scenarios requiring compact encoding of large alphanumeric data, such as inventory tags or shipping labels. Developers often adjust layout parameters (columns, rows) and image settings before exporting to common formats like PNG.
// Prompt: Create a Codablock‑F barcode encoding 20 characters, Columns 20, Rows 0, and save PNG.
// Tags: codablock-f, barcode generation, png, aspose.barcode, encode-types, image-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Codablock‑F barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode, configures its layout, and writes the PNG file to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CodablockF.png");

        // The data to encode – exactly 20 characters as required.
        string codeText = "12345678901234567890";

        // Initialize the barcode generator with Codablock‑F symbology and the provided text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, codeText))
        {
            // Optional: set the module (pixel) size for better visual clarity.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Configure the barcode layout: 20 columns, rows calculated automatically (0).
            generator.Parameters.Barcode.Codablock.Columns = 20;
            generator.Parameters.Barcode.Codablock.Rows = 0;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}