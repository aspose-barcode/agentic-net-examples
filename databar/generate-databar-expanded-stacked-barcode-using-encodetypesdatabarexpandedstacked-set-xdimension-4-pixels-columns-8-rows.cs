// Title: Generate DataBar Expanded Stacked barcode and save as PNG
// Description: Demonstrates creating a DataBar Expanded Stacked barcode using Aspose.BarCode, configuring dimensions, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DatabarExpandedStacked. Typical use cases include generating high‑density linear barcodes for retail or inventory applications, where developers need to set X‑dimension, column, and row parameters before exporting the image. The snippet shows common steps: instantiate the generator, adjust barcode parameters, and save the result.
// Prompt: Generate DataBar Expanded Stacked barcode using EncodeTypes.DatabarExpandedStacked, set XDimension 4 pixels, Columns 8, Rows 4, save PNG.
// Tags: databar, expanded stacked, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DataBar Expanded Stacked barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "DatabarExpandedStacked.png");

        // Initialize the barcode generator with the DataBar Expanded Stacked symbology and sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DatabarExpandedStacked, "(01)12345678901231"))
        {
            // Set the X-dimension (module width) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Configure the DataBar layout: 8 columns and 4 rows.
            generator.Parameters.Barcode.DataBar.Columns = 8;
            generator.Parameters.Barcode.DataBar.Rows = 4;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputFile}");
    }
}