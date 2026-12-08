// Title: Generate GS1 DataMatrix barcode with custom module size and BMP output
// Description: Demonstrates creating a GS1 DataMatrix barcode, setting the module size to 5 pixels, and saving it as a BMP image file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on GS1 DataMatrix symbology. It shows how to configure barcode parameters such as X‑dimension (module size) and export the result using the BarcodeGenerator class. Developers often need to generate GS1‑compliant DataMatrix codes for product identification and export them in raster formats like BMP for integration with legacy systems.
// Prompt: Generate a GS1 DataMatrix barcode, set module size to 5 pixels, and export as BMP.
// Tags: gs1datamatrix, datamatrix, barcode, generation, module-size, bmp, aspnet, aspnetcore, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 DataMatrix barcode with a custom module size and saving it as a BMP file.
/// </summary>
class Program
{
    /// <summary>
    /// Creates the barcode and saves it to the current directory.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output BMP file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1_datamatrix.bmp");

        // Define the barcode content using GS1 Application Identifier (01) and a sample GTIN.
        string codeText = "(01)12345678901231";

        // Initialize the barcode generator for GS1 DataMatrix symbology with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, codeText))
        {
            // Set the module (X dimension) size to 5 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Save the generated barcode as a BMP image.
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"GS1 DataMatrix barcode saved to: {outputPath}");
    }
}