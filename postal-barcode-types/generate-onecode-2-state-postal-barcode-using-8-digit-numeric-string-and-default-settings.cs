// Title: Generate OneCode 2‑state postal barcode with 8‑digit numeric string
// Description: Demonstrates creating a OneCode 2‑state postal barcode using Aspose.BarCode with default settings and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.OneCode. Typical use cases include generating postal barcodes for mail sorting and tracking. Developers often need to configure code text, output format, and save the image, which this snippet shows.
// Prompt: Generate a OneCode 2‑state postal barcode using an 8‑digit numeric string and default settings.
// Tags: onecode, postal barcode, barcode generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a OneCode 2‑state postal barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output file path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the 8‑digit numeric string to encode.
        string codeText = "12345678";

        // Build the output directory path relative to the current working directory.
        string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDirectory); // Ensure the directory exists.

        // Full path for the generated PNG file.
        string outputPath = Path.Combine(outputDirectory, "OneCode8Digits.png");

        try
        {
            // Initialize the barcode generator with OneCode symbology and the provided code text.
            using (var generator = new BarcodeGenerator(EncodeTypes.OneCode, codeText))
            {
                // Save the barcode image using default settings.
                generator.Save(outputPath, BarCodeImageFormat.Png);
                Console.WriteLine($"OneCode barcode saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation.
            Console.WriteLine($"Error generating OneCode barcode: {ex.Message}");
        }
    }
}