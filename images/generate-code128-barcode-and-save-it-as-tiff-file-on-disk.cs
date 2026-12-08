// Title: Generate Code128 barcode and save as TIFF
// Description: This example creates a Code128 barcode with sample data and writes it to a TIFF image file on disk.
// Category-Description: Demonstrates the use of Aspose.BarCode's generation API to encode data in Code128 symbology, create a BarcodeGenerator instance, and save the result in a TIFF image. Typical for applications needing high‑density linear barcodes for inventory, shipping, or labeling. Developers often work with EncodeTypes, BarcodeGenerator, and BarCodeImageFormat classes to produce barcode images in various formats.
// Prompt: Generate a Code128 barcode and save it as a TIFF file on disk.
// Tags: code128, barcode, generation, tiff, aspose.barcode, imageformat

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode and saves it as a TIFF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working directory.
        string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists; create it if it does not.
        if (!Directory.Exists(outputDirectory))
        {
            Directory.CreateDirectory(outputDirectory);
        }

        // Build the full path for the output TIFF file.
        string outputFile = Path.Combine(outputDirectory, "code128.tiff");

        // Create a BarcodeGenerator for Code128 symbology with the sample data "12345678".
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Save the generated barcode image to the specified file in TIFF format.
            generator.Save(outputFile, BarCodeImageFormat.Tiff);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Code128 barcode saved to: {outputFile}");
    }
}