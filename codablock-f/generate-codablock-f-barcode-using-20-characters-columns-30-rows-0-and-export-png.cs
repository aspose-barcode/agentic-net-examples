// Title: Generate Codablock‑F Barcode and Save as PNG
// Description: Demonstrates creating a Codablock‑F barcode with a 20‑character payload, configuring columns and rows, and exporting the image to PNG format.
// Category-Description: Shows how to use Aspose.BarCode's BarcodeGenerator to produce 2‑D barcodes. This example belongs to the barcode generation category, focusing on Codablock‑F symbology. It covers setting barcode parameters such as X‑dimension, columns, and rows, and saving the result in common image formats. Developers often need these steps when integrating barcode creation into .NET applications for labeling, inventory, or data encoding.
// Prompt: Generate a Codablock‑F barcode using 20 characters, Columns 30, Rows 0, and export PNG.
// Tags: codablock-f, barcode generation, png, aspose.barcode, encode types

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
    /// Entry point of the application. Creates the output directory, configures the barcode,
    /// saves it to a PNG file, and writes the result path to the console.
    /// </summary>
    static void Main()
    {
        // Define a temporary folder to store the generated barcode image.
        string outputDir = Path.Combine(Path.GetTempPath(), "CodablockFExample");
        Directory.CreateDirectory(outputDir);

        // Full file path for the PNG output.
        string outputPath = Path.Combine(outputDir, "CodablockF.png");

        // The data to encode – exactly 20 characters as required.
        string codeText = "12345678901234567890";

        // Initialize the barcode generator with Codablock‑F symbology and the data.
        using (var generator = new BarcodeGenerator(EncodeTypes.CodablockF, codeText))
        {
            // Set the X‑dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure the Codablock‑F specific parameters: 30 columns, automatic row count (0).
            generator.Parameters.Barcode.Codablock.Columns = 30;
            generator.Parameters.Barcode.Codablock.Rows = 0;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}