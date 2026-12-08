// Title: Center-aligned text for multiple EAN‑13 barcodes
// Description: Demonstrates how to generate a set of EAN‑13 barcode images with the human‑readable text centered beneath each barcode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and CodetextParameters to control barcode appearance. Typical scenarios include batch creation of product barcodes where consistent text alignment improves readability. Developers often need to adjust X‑dimension, text alignment, and output format when automating barcode image production.
// Prompt: Center-align barcode text for a collection of EAN‑13 barcodes by setting CodetextParameters.Alignment to TextAlignment.Center.
// Tags: ean13, barcode, text alignment, generation, png, aspnet.barcode, codetextparameters

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates multiple EAN‑13 barcode images with centered human‑readable text.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates sample EAN‑13 codes, configures barcode generation parameters,
    /// saves each barcode as a PNG file, and writes a summary to the console.
    /// </summary>
    static void Main()
    {
        // Sample EAN‑13 codes (12 digits; checksum will be calculated automatically)
        List<string> ean13Codes = new List<string>
        {
            "123456789012",
            "987654321098",
            "555555555555",
            "111111111111",
            "222222222222"
        };

        // Determine output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Ean13Barcodes");
        Directory.CreateDirectory(outputDir);

        // Generate a barcode image for each code
        for (int i = 0; i < ean13Codes.Count; i++)
        {
            string code = ean13Codes[i];
            string filePath = Path.Combine(outputDir, $"Ean13_{i + 1}.png");

            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.EAN13, code))
            {
                // Set barcode visual parameters
                generator.Parameters.Barcode.XDimension.Pixels = 2;
                // Center-align the human‑readable text beneath the barcode
                generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Center;

                // Save the generated barcode as a PNG file
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
        }

        // Write a summary of the operation to the console
        Console.WriteLine($"Generated {ean13Codes.Count} EAN-13 barcode images in: {outputDir}");
    }
}