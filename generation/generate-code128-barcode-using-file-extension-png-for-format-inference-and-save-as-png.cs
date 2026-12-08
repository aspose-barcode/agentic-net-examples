// Title: Generate Code128 barcode and save as PNG
// Description: Demonstrates creating a Code128 barcode using Aspose.BarCode, inferring PNG format from the .png file extension, and saving the image to disk.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Code128. Typical use cases include creating product labels, shipping tags, or inventory codes where Code128 symbology is required. Developers often need to specify the barcode value, choose an output format (inferred from file extension), and handle file I/O for saving the generated image.
// Prompt: Generate a Code128 barcode using file extension ".png" for format inference and save as PNG.
// Tags: code128, barcode, generation, png, aspose.barcode, encode types, image format

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates output directory, generates the barcode, saves it, and reports the result.
    /// </summary>
    static void Main(string[] args)
    {
        // Determine the output directory path relative to the current working directory
        string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDirectory);

        // Build the full file path for the PNG output using the .png extension for format inference
        string outputPath = Path.Combine(outputDirectory, "code128.png");

        try
        {
            // Initialize the barcode generator with Code128 symbology and the desired data string
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
            {
                // Save the generated barcode image; format is inferred from the .png extension
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user that the barcode was saved successfully
            Console.WriteLine($"Code128 barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors that occurred during barcode generation or saving
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}