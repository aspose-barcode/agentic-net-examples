// Title: Generate a GS1 Code128 barcode and save as PNG
// Description: Demonstrates creating a GS1 Code128 barcode containing AI data "(01)22222222222226" and saving it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.GS1Code128. Developers commonly use these APIs to embed GS1 Application Identifiers in barcodes for product identification, inventory, and supply chain management, and to export the result to common image formats such as PNG.
// Prompt: Create a GS1 Code128 barcode with AI data "(01)22222222222226" and save as PNG.
// Tags: gs1code128, barcode generation, png output, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 Code128 barcode with AI data and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "gs1code128.png");

        // Create a BarcodeGenerator for GS1 Code128 with the specified AI data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1Code128, "(01)22222222222226"))
        {
            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}