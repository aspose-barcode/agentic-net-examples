// Title: Generate Code128 barcode and save as BMP
// Description: Demonstrates creating a Code128 barcode using Aspose.BarCode and saving it as a BMP image file on disk.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes to produce barcodes. Typical use cases include generating product labels, shipping codes, or inventory identifiers. Developers often need to create barcodes in various formats and save them to files for later use.
// Prompt: Generate a Code128 barcode and save it as a BMP file on disk.
// Tags: code128, barcode generation, bmp, aspose.barcode, encode types, image output

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode;

/// <summary>
/// Demonstrates generating a Code128 barcode and saving it as a BMP file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a barcode image and writes its location to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output BMP file
        string outputPath = Path.Combine(Environment.CurrentDirectory, "Code128.bmp");

        // Initialize the barcode generator with Code128 symbology and the desired data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Save the generated barcode as a BMP image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}