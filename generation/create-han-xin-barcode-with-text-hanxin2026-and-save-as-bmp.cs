// Title: Generate a Han Xin barcode and save as BMP
// Description: Demonstrates creating a Han Xin symbology barcode with the text "HANXIN2026" and saving it as a BMP image file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator with EncodeTypes.HanXin. Developers often need to generate high‑density 2‑D barcodes for inventory or tracking, and this snippet illustrates the typical workflow: instantiate the generator, set the symbology and data, and save the image in a desired format such as BMP.
// Prompt: Create a Han Xin barcode with text "HANXIN2026" and save as BMP.
// Tags: hanxin, barcode, generation, bmp, aspose.barcode, encode-types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a Han Xin barcode and saving it as a BMP image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output BMP file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "HanXin2026.bmp");

        // Create a BarcodeGenerator for Han Xin symbology with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, "HANXIN2026"))
        {
            // Save the generated barcode image to the specified path in BMP format.
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}