// Title: Generate DataBar Expanded Stacked barcode and save as PNG
// Description: This example creates a DataBar Expanded Stacked barcode using Aspose.BarCode, sets the column count to 4, and saves the image as a PNG file.
// Category-Description: Demonstrates barcode generation with Aspose.BarCode, focusing on the BarcodeGenerator class and EncodeTypes enumeration. Typical use cases include product labeling, inventory tracking, and retail scanning where DataBar symbologies are required. Developers often need to customize parameters such as column count and output format, then persist the barcode image for downstream processing.
// Prompt: Generate DataBar Expanded Stacked barcode using EncodeTypes.DatabarExpandedStacked, set Columns 4, save PNG.
// Tags: databar, expanded stacked, barcode generation, png, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a DataBar Expanded Stacked barcode and save it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its parameters, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path where the PNG image will be saved.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DatabarExpandedStacked.png");

        // Initialize the barcode generator with the desired symbology and data.
        using (var generator = new BarcodeGenerator(EncodeTypes.DatabarExpandedStacked, "(01)12345678901231"))
        {
            // Set the number of columns for the DataBar Expanded Stacked barcode.
            generator.Parameters.Barcode.DataBar.Columns = 4;

            // Save the generated barcode image in PNG format to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}