// Title: Generate ITF-14 barcode and save as PNG
// Description: Demonstrates creating a 14‑digit ITF‑14 barcode using Aspose.BarCode default settings and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.ITF14. Typical use cases include creating product packaging barcodes for logistics and inventory. Developers often need to generate barcodes programmatically and export them to common image formats such as PNG.
// Prompt: Generate an ITF‑14 barcode with a 14‑digit payload using default settings and save as PNG.
// Tags: itf-14, barcode generation, png, aspose.barcode, encode types, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an ITF‑14 barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a BarcodeGenerator for ITF‑14, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the output file path in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF14.png");
        // 14‑digit payload for the ITF‑14 barcode.
        string codeText = "12345678901231";

        // Initialize the generator with ITF‑14 symbology and the payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, codeText))
        {
            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"ITF-14 barcode saved to: {outputPath}");
    }
}