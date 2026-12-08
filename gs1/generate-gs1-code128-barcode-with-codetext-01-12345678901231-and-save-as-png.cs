// Title: Generate GS1 Code128 barcode and save as PNG
// Description: Demonstrates creating a GS1 Code128 barcode with a specific GS1 Application Identifier and saving it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.GS1Code128. Developers commonly generate GS1 barcodes for product identification, inventory, and logistics, and need to output them in common image formats such as PNG.
// Prompt: Generate a GS1 Code128 barcode with CodeText "(01)12345678901231" and save as PNG.
// Tags: gs1code128, barcode generation, png output, aspose.barcode, encode types, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 Code128 barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a BarcodeGenerator, configures it, and saves the barcode image.
    /// </summary>
    static void Main()
    {
        // Determine the output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1code128.png");

        // Initialize the barcode generator with GS1 Code128 symbology and the required code text
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1Code128, "(01)12345678901231"))
        {
            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}