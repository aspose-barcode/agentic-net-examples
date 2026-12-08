// Title: Generate Codabar Barcode and Save as PNG
// Description: Demonstrates how to create a Codabar barcode using Aspose.BarCode, set the code text, and export the image to a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to produce barcodes. Typical scenarios include inventory labeling, shipping tags, and point‑of‑sale systems where Codabar is required. Developers often need to configure barcode parameters and save the result in common image formats for downstream processing or printing.
/// Prompt: Instantiate BarCodeBuilder, set CodeText, select Codabar symbology, and render to PNG file.
/// Tags: barcode, codabar, generation, png, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Sample program that generates a Codabar barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the output folder, builds a Codabar barcode,
    /// configures optional parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the generated PNG file
        string outputPath = Path.Combine(outputDir, "CodabarSample.png");

        // Sample code text for Codabar (must include start/stop characters)
        string codeText = "A12345B";

        // Create a BarcodeGenerator for Codabar symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, codeText))
        {
            // Optional: set X dimension (module width) for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Codabar barcode saved to: {outputPath}");
    }
}