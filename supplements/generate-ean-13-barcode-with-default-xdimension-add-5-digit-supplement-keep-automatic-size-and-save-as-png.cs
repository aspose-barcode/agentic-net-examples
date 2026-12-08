// Title: Generate EAN‑13 barcode with 5‑digit supplement and save as PNG
// Description: Demonstrates creating an EAN‑13 barcode, attaching a 5‑digit EAN‑5 supplement, and saving the image as PNG using default XDimension.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use BarcodeGenerator with EncodeTypes.EAN13, configure supplement data, and export to common image formats. Developers commonly need to produce barcodes for retail labeling, inventory, and POS systems, requiring automatic sizing and optional supplements. The key API classes shown are BarcodeGenerator, EncodeTypes, and BarCodeImageFormat, useful for quick barcode creation in .NET applications.
// Prompt: Generate an EAN‑13 barcode with default XDimension, add 5‑digit supplement, keep automatic size, and save as PNG.
// Tags: ean13, ean5, supplement, barcode, generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an EAN‑13 barcode with a 5‑digit supplement and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, applies the supplement, and writes the PNG to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the system temporary directory.
        string outputPath = Path.Combine(Path.GetTempPath(), "Ean13Supplement.png");

        // Initialize the generator with EAN‑13 symbology and the main barcode data.
        using (var generator = new BarcodeGenerator(EncodeTypes.EAN13, "1234567890128"))
        {
            // Configure a 5‑digit supplement (EAN‑5) to be appended to the main barcode.
            generator.Parameters.Barcode.Supplement.SupplementData = "12345";

            // Save the barcode image as PNG. No size is set, so the generator uses automatic sizing.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"EAN‑13 barcode with supplement saved to: {outputPath}");
    }
}