// Title: Generate GS1 Code128 Barcode and Save as PNG
// Description: Demonstrates creating a GS1 Code128 barcode using Aspose.BarCode and saving it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes to produce barcodes. Typical use cases include creating product identifiers, shipping labels, and inventory tags where GS1 Code128 is required. Developers often need to generate barcodes programmatically and export them to common image formats such as PNG.
// Prompt: Generate a GS1 Code128 barcode with default checksum setting and save the image to disk.
// Tags: gs1, code128, barcode, generation, png, aspose.barcode, aspose.barcode.generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Code128 barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Code128.png");

        // Create a BarcodeGenerator for GS1 Code128 with the sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1Code128, "(01)12345678901231"))
        {
            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}