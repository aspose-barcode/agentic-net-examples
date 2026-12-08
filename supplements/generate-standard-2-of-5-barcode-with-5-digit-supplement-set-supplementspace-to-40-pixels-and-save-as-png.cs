// Title: Generate Standard 2‑of‑5 barcode with 5‑digit supplement and custom supplement spacing
// Description: Demonstrates creating a Standard 2‑of‑5 barcode, adding a five‑digit supplement, configuring the supplement spacing, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Standard2of5, set supplement data via the Parameters.Barcode.Supplement properties, and control visual layout such as SupplementSpace. Typical use cases include encoding numeric data for inventory, shipping, or retail applications where a supplemental code is required. Developers often need to customize supplement spacing and export the barcode to common image formats.
// Prompt: Generate a Standard 2‑of‑5 barcode with a 5‑digit supplement, set SupplementSpace to 40 pixels, and save as PNG.
// Tags: standard2of5, supplement, barcode generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Standard 2‑of‑5 barcode with a numeric supplement,
/// configuring supplement spacing, and saving the image as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, generates the barcode,
    /// and writes the file path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "Standard2of5_Supplement5.png");

        // Define main barcode data and supplement data
        string mainCode = "123456";
        string supplement = "12345";

        // Initialize the generator with Standard2of5 symbology
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Standard2of5, mainCode))
        {
            // Set the supplement data and the space (in pixels) between main code and supplement
            generator.Parameters.Barcode.Supplement.SupplementData = supplement;
            generator.Parameters.Barcode.Supplement.SupplementSpace.Pixels = 40;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}