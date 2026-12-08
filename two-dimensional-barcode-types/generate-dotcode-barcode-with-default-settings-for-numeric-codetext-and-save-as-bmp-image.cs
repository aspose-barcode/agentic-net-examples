// Title: Generate DotCode barcode with numeric data and save as BMP
// Description: Demonstrates creating a DotCode barcode using Aspose.BarCode with a numeric CodeText and saving the result as a BMP image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DotCode. Typical use cases include generating compact DotCode symbols for inventory, tracking, or data encoding where a small, high‑density barcode is required. Developers often need to set the symbology, provide the data string, and choose an output image format such as BMP, PNG, or JPEG.
// Prompt: Generate a DotCode barcode with default settings for numeric CodeText and save as BMP image.
// Tags: dotcode, barcode, generation, bmp, aspose.barcode, encode types, image format

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a DotCode barcode with numeric content and saving it as a BMP file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a BarcodeGenerator for DotCode, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DotCodeNumeric.bmp");

        // Initialize the barcode generator with DotCode symbology and numeric text "12345"
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "12345"))
        {
            // Save the generated barcode as a BMP image
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}