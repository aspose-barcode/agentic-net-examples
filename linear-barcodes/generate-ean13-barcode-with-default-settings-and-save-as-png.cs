// Title: Generate EAN13 Barcode and Save as PNG
// Description: Demonstrates creating an EAN‑13 barcode with default settings using Aspose.BarCode and saving it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes to produce common product barcodes such as EAN13. Typical use cases include generating labels for retail items, inventory tracking, and packaging. Developers often need to create barcodes quickly with default settings and export them to common image formats like PNG for integration into web or print workflows.
// Prompt: Generate an EAN13 barcode with default settings and save as PNG.
// Tags: ean13, barcode, generation, png, aspose.barcode, encode, imageformat

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an EAN13 barcode using Aspose.BarCode
/// and saves the result as a PNG image file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Creates a BarcodeGenerator, saves the barcode image, and writes the output path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ean13.png");

        // Initialize the barcode generator with EAN13 symbology and a valid 13‑digit value.
        using (var generator = new BarcodeGenerator(EncodeTypes.EAN13, "1234567890128"))
        {
            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"EAN13 barcode saved to: {outputPath}");
    }
}