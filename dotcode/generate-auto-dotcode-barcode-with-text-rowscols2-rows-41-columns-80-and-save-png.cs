// Title: Generate Auto DotCode barcode with custom rows and columns
// Description: Demonstrates creating an Auto DotCode barcode with the text "RowsCols2", configuring its rows and columns, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.DotCode. It illustrates setting specific DotCode parameters such as rows and columns, a common requirement for developers needing precise control over 2D barcode dimensions for printing or scanning applications.
// Prompt: Generate an Auto DotCode barcode with text 'RowsCols2', rows 41, columns 80, and save PNG.
// Tags: dotcode, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an Auto DotCode barcode with custom rows and columns and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeRows41Columns80.png");

        // Initialize the barcode generator for DotCode symbology with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "RowsCols2"))
        {
            // Set the number of rows and columns for the DotCode barcode.
            generator.Parameters.Barcode.DotCode.Rows = 41;
            generator.Parameters.Barcode.DotCode.Columns = 80;

            // Save the generated barcode image as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}