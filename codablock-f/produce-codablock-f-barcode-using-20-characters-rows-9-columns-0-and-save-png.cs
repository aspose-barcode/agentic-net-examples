// Title: Generate Codablock‑F Barcode and Save as PNG
// Description: Creates a Codablock‑F barcode containing 20 characters, configures 9 rows with automatic column count, and saves the image as a PNG file.
// Category-Description: This example demonstrates how to use Aspose.BarCode to generate 2‑D barcodes. It focuses on the BarcodeGenerator class with EncodeTypes.CodablockF, showing how to set layout parameters such as rows and columns, adjust module size, and export the result to a PNG image. Developers working with inventory, shipping labels, or any application that requires compact high‑density data encoding will find this pattern useful.
// Prompt: Produce a Codablock‑F barcode using 20 characters, Rows 9, Columns 0, and save PNG.
// Tags: codablock-f, barcode generation, png, aspose.barcode, encode-types, image-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a Codablock‑F barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures its layout, and writes the PNG file.
    /// </summary>
    static void Main()
    {
        // Define the data to encode – exactly 20 characters as required.
        string codeText = "12345678901234567890";

        // Build the full output path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CodablockF.png");

        try
        {
            // Initialize the generator with Codablock‑F symbology and the data string.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, codeText))
            {
                // Optional: set the size of a single module (pixel width) for better readability.
                generator.Parameters.Barcode.XDimension.Pixels = 2;

                // Configure the barcode layout: 9 rows, automatic column count (0).
                generator.Parameters.Barcode.Codablock.Rows = 9;
                generator.Parameters.Barcode.Codablock.Columns = 0;

                // Save the generated barcode as a PNG image to the specified path.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the file was saved.
            Console.WriteLine($"Codablock-F barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation or saving.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}