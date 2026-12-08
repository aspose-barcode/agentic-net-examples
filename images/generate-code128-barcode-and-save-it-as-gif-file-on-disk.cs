// Title: Generate Code128 barcode and save as GIF
// Description: Demonstrates creating a Code128 barcode using Aspose.BarCode and saving it as a GIF image file on disk.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes to produce barcodes. Typical use cases include creating product labels, shipping tags, or inventory codes where Code128 symbology is required. Developers often need to generate barcodes programmatically and export them to common image formats such as GIF, PNG, or JPEG.
// Prompt: Generate a Code128 barcode and save it as a GIF file on disk.
// Tags: code128, barcode generation, gif output, aspose.barcode, encode types, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode and saving it as a GIF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode and writes it to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output GIF file in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.gif");

        // Initialize the barcode generator with Code128 symbology and the desired data string
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Save the generated barcode image as a GIF file to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Gif);
        }

        // Output the location of the saved barcode file to the console
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}