// Title: Generate Dutch KIX barcode and save as PNG
// Description: Demonstrates creating a Dutch KIX barcode with default settings using Aspose.BarCode and writing the image to a PNG file on disk.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes to produce barcodes. Typical use cases include generating product codes, shipping labels, or inventory tags where Dutch KIX symbology is required. Developers often need to configure the generator, specify output format, and save the image to a file.
// Prompt: Generate a Dutch KIX barcode using default settings and write the PNG file to disk.
// Tags: dutch,kix,barcode,generation,png,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Dutch KIX barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode and writes it to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DutchKIX.png");

        // Create a barcode generator for Dutch KIX symbology with the sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.DutchKIX, "123456ASPOSE"))
        {
            // Save the generated barcode image in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Dutch KIX barcode saved to: {outputPath}");
    }
}