// Title: Generate Auto DotCode barcode with custom grid and save as PNG
// Description: Demonstrates creating an Auto DotCode barcode with specific rows and columns, encoding the text "GridTest", and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure DotCode parameters such as rows and columns using the BarcodeGenerator class. Typical use cases include generating high‑density DotCode symbols for inventory, tracking, or data‑matrix‑like applications where custom grid sizes are required. Developers often need to set EncodeTypes, adjust barcode parameters, and export the image in common formats like PNG.
// Prompt: Generate an Auto DotCode barcode with text 'GridTest', rows 41, columns 80, and save PNG.
// Tags: dotcode, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DotCode barcode with a custom grid and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates the barcode, configures its grid size, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCode_GridTest.png");

        // Initialize the barcode generator for DotCode symbology with the desired text.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.DotCode, "GridTest"))
        {
            // Set the custom grid dimensions: 41 rows and 80 columns.
            gen.Parameters.Barcode.DotCode.Rows = 41;
            gen.Parameters.Barcode.DotCode.Columns = 80;

            // Save the generated barcode image as a PNG file.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}