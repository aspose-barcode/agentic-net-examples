// Title: Generate Code39 barcode and save as GIF
// Description: Demonstrates creating a Code39 barcode with the data "HELLO123" and saving it as a GIF image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes to produce barcodes. Typical use cases include creating product labels, inventory tags, or any scenario requiring Code39 symbology. Developers often need to generate barcodes programmatically and export them to common image formats such as GIF, PNG, or JPEG.
// Prompt: Create a Code39 barcode with data "HELLO123" and save as GIF.
// Tags: code39, barcode, generation, gif, aspose.barcode, encode, imageformat

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code39 barcode and saves it as a GIF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file name and format.
        string outputPath = "Code39_HELLO123.gif";

        // Create a BarcodeGenerator for Code39 symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "HELLO123"))
        {
            // Save the generated barcode image as a GIF file.
            generator.Save(outputPath, BarCodeImageFormat.Gif);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}