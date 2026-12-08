// Title: Generate Center-Aligned Code128 Barcode and Save as PNG
// Description: This example creates a Code128 barcode with the text "1234567890", centers the human‑readable text, and saves the result as a PNG image.
// Category-Description: Demonstrates basic barcode generation using Aspose.BarCode. It covers creating a BarcodeGenerator, configuring CodeTextParameters (alignment), and exporting the barcode to a PNG file. Developers working with barcode creation, formatting, and image output commonly use the BarcodeGenerator class and its Parameters property to customize appearance.
// Prompt: Create a barcode, set CodeTextParameters.Alignment to TextAlignment.Center, and save the image as PNG.
// Tags: code128, barcode generation, text alignment, png output, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a Code128 barcode with centered text and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures text alignment, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working directory
        string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        // Ensure the output directory exists
        Directory.CreateDirectory(outputDirectory);
        // Build the full file path for the PNG image
        string outputPath = Path.Combine(outputDirectory, "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the desired data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Center the human‑readable text beneath the barcode
            generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Center;
            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}