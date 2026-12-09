// Title: Generate Auto DotCode barcode with custom grid and save as PNG
// Description: Demonstrates creating an Auto DotCode barcode with specific rows and columns, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure DotCode parameters such as rows and columns using the BarcodeGenerator class. Typical use cases include generating high‑density DotCode symbols for inventory or tracking applications. Developers often need to customize grid size and export the barcode to common image formats like PNG.
// Prompt: Generate an Auto DotCode barcode with text 'GridTest2', rows 41, columns 80, and save PNG.
// Tags: dotcode, barcode, generation, png, aspose.barcode, encode-types, image-export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an Auto DotCode barcode with custom grid dimensions and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a DotCode barcode with text "GridTest2", sets rows and columns, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCode_GridTest2.png");

        // Initialize the barcode generator for DotCode symbology with the desired text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "GridTest2"))
        {
            // Set the DotCode grid size: 41 rows and 80 columns
            generator.Parameters.Barcode.DotCode.Rows = 41;
            generator.Parameters.Barcode.DotCode.Columns = 80;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}