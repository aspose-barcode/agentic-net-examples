// Title: Generate Deutsche Post Identcode barcode and save as GIF
// Description: Demonstrates creating a Deutsche Post Identcode barcode with sample data and saving it as a GIF image file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DeutschePostIdentcode to produce a barcode image. Typical use cases include generating shipping labels or postal barcodes for German postal services. Developers often need to create barcodes, specify symbology, and export to common image formats such as GIF, PNG, or JPEG.
// Prompt: Create a Deutsche Post Identcode barcode with data "12345678901" and save as GIF.
// Tags: barcode, generation, deutschepostidentcode, gif, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode;

/// <summary>
/// Demonstrates creating a Deutsche Post Identcode barcode and saving it as a GIF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output GIF file in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "identcode.gif");

        // Initialize the barcode generator with the Deutsche Post Identcode symbology and the data string
        using (var generator = new BarcodeGenerator(EncodeTypes.DeutschePostIdentcode, "12345678901"))
        {
            // Save the generated barcode image in GIF format to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Gif);
        }

        // Output the location where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}