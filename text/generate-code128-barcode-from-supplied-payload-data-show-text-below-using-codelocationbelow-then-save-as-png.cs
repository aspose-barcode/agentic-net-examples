// Title: Generate Code128 Barcode with Text Below and Save as PNG
// Description: Creates a Code128 barcode from a given string, positions the human‑readable text below the barcode, and writes the image to a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to use the BarcodeGenerator class with EncodeTypes.Code128, configure CodeTextParameters, and save the result in PNG format. Typical use cases include creating product labels, shipping tags, or inventory codes where a Code128 symbology is required. Developers often need to adjust text location, image format, and output paths when integrating barcode creation into .NET applications.
// Prompt: Generate a Code128 barcode from supplied payload data, show text below using CodeLocation.Below, then save as PNG.
// Tags: code128, barcode generation, text location, png output, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode, placing the human‑readable text below the barcode,
/// and saving the result as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and handles any errors.
    /// </summary>
    static void Main()
    {
        // Define the data to encode in the barcode.
        string payload = "Aspose123";

        // Build the output directory path and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "Code128.png");

        try
        {
            // Initialize the barcode generator with Code128 symbology and the payload.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
            {
                // Set the human‑readable text to appear below the barcode.
                generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

                // Save the generated barcode image as PNG.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the file was saved.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation or saving.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}