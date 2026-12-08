// Title: Generate DataBar Expanded Stacked barcode and save as PNG
// Description: Demonstrates creating a DataBar Expanded Stacked barcode using Aspose.BarCode, configuring rows and columns, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.DatabarExpandedStacked. Developers often need to generate high‑density linear barcodes for retail and logistics, adjusting layout parameters such as rows and columns to meet specification requirements. The snippet illustrates typical steps: initializing the generator, setting DataBar layout properties, adjusting module size, and exporting the result.
// Prompt: Generate DataBar Expanded Stacked barcode using EncodeTypes.DatabarExpandedStacked, combine 18 segments into 9 strings, set Rows 5, save PNG.
// Tags: databar, expanded stacked, barcode generation, png, aspose.barcode, encode types, rows, columns

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a DataBar Expanded Stacked barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode, configures layout, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DatabarExpandedStacked.png");

        // Initialize the barcode generator with the desired symbology and data.
        using (var generator = new BarcodeGenerator(EncodeTypes.DatabarExpandedStacked, "(01)12345678901231"))
        {
            // Configure the DataBar layout: 5 rows and 9 columns (combining 18 segments into 9 strings).
            generator.Parameters.Barcode.DataBar.Rows = 5;
            generator.Parameters.Barcode.DataBar.Columns = 9;

            // Optional: set the module (X) dimension to control the barcode's visual size.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}