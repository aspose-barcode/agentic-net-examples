// Title: Generate DataBar Expanded Stacked barcode and save as PNG
// Description: Demonstrates creating a DataBar Expanded Stacked barcode using Aspose.BarCode, configuring XDimension, columns, rows, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.DatabarExpandedStacked. Developers often need to generate high‑density linear barcodes for retail and logistics, adjusting size parameters such as XDimension, columns, and rows to meet specification requirements. The snippet illustrates typical steps: instantiate the generator, set barcode parameters, and export the image.
// Prompt: Generate DataBar Expanded Stacked barcode using EncodeTypes.DatabarExpandedStacked, set XDimension 2 pixels, Columns 5, Rows 2, save PNG.
// Tags: databar, expandedstacked, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DataBar Expanded Stacked barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode, configures its parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DatabarExpandedStacked.png");

        // Create a BarcodeGenerator for the DataBar Expanded Stacked symbology with sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DatabarExpandedStacked, "(01)12345678901231"))
        {
            // Set the X-dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure the DataBar specific parameters: 5 columns and 2 rows.
            generator.Parameters.Barcode.DataBar.Columns = 5;
            generator.Parameters.Barcode.DataBar.Rows = 2;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}