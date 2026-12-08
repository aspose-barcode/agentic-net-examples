// Title: Generate Interleaved 2‑of‑5 barcode with numeric supplement and save as PNG
// Description: Demonstrates creating an Interleaved 2‑of‑5 barcode, adding a 5‑digit supplemental code, letting Aspose.BarCode calculate the image size automatically, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.Interleaved2of5, configuring supplemental data via the Parameters.Barcode.Supplement property, and exporting the image with BarCodeImageFormat. Typical scenarios include generating machine‑readable labels for inventory, shipping, or retail where Interleaved 2‑of‑5 with supplements is required. Developers often need quick code snippets that show how to set up the generator, apply supplemental data, and save the barcode in common image formats.
// Prompt: Generate an Interleaved 2‑of‑5 barcode with a 5‑digit supplement, let library compute size, and save as PNG.
// Tags: interleaved2of5, supplement, barcode generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an Interleaved 2‑of‑5 barcode with a numeric supplement and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, applies a 5‑digit supplement, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Interleaved2of5_WithSupplement.png");

        // Initialize the barcode generator with Interleaved 2‑of‑5 symbology and primary data
        using (var generator = new BarcodeGenerator(EncodeTypes.Interleaved2of5, "12345678"))
        {
            // Set the 5‑digit supplemental data
            generator.Parameters.Barcode.Supplement.SupplementData = "12345";

            // Save the generated barcode as a PNG; size is calculated automatically
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}