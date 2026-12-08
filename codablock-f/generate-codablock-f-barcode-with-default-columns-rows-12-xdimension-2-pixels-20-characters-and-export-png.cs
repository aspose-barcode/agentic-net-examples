// Title: Generate Codablock‑F Barcode and Save as PNG
// Description: Demonstrates creating a Codablock‑F barcode with specific rows and X‑dimension, then exporting it to a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.CodablockF. Typical use cases include generating high‑capacity barcodes for inventory, shipping labels, or product packaging. Developers often need to configure barcode parameters such as rows, columns, and XDimension before saving the image in a desired format.
// Prompt: Generate a Codablock‑F barcode with default columns, Rows 12, XDimension 2 pixels, 20 characters, and export PNG.
// Tags: codablock-f, barcode generation, png export, aspose.barcode, encode-types, xdimension, rows

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Codablock‑F barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CodablockF.png");

        // The data to encode – exactly 20 characters as required.
        string codeText = "12345678901234567890";

        // Initialize the barcode generator with Codablock‑F symbology and the provided text.
        using (var generator = new BarcodeGenerator(EncodeTypes.CodablockF, codeText))
        {
            // Set the X‑dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure the barcode to use 12 rows (default columns are used automatically).
            generator.Parameters.Barcode.Codablock.Rows = 12;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}