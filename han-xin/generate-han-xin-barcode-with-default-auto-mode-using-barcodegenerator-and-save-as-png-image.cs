// Title: Generate Han Xin barcode and save as PNG
// Description: Demonstrates creating a Han Xin barcode using Aspose.BarCode's BarcodeGenerator with default Auto mode and saving it as a PNG image.
// Category-Description: This example belongs to the barcode generation category of Aspose.BarCode. It shows how to use the BarcodeGenerator class with EncodeTypes.HanXin to produce a barcode, a common task for developers needing to embed data in printed materials or digital assets. Typical use cases include generating QR‑like symbols for inventory, tracking, or marketing, where the Han Xin symbology provides high data density.
// Prompt: Generate a Han Xin barcode with default Auto mode using BarcodeGenerator and save as PNG image.
// Tags: hanxin, barcode, generation, png, aspose.barcode, encode types, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Han Xin barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a BarcodeGenerator for Han Xin symbology, saves the image, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "HanXin.png");

        // Initialize the generator with Han Xin symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, "Sample123"))
        {
            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}