// Title: Create DataBar Expanded Stacked barcode and save as BMP
// Description: Demonstrates generating a DataBar Expanded Stacked barcode with three columns and an aspect ratio of eight, then saving it as a BMP image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.DatabarExpandedStacked. Typical use cases include retail product labeling, GS1 compliance, and any scenario requiring high‑density linear barcodes. Developers often need to configure DataBar parameters such as column count and aspect ratio before exporting the barcode to common image formats.
// Prompt: Create DataBar Expanded Stacked barcode with three columns, aspect ratio eight, save BMP image.
// Tags: databar, expanded stacked, barcode, generation, bmp, aspose.barcode, encode types, image format

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DataBar Expanded Stacked barcode and saves it as a BMP image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode with specified columns and aspect ratio, then writes the file path to console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output BMP file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DatabarExpandedStacked.bmp");

        // The data to encode; includes an Application Identifier (01) for a GTIN-14 value
        string codeText = "(01)12345678901231";

        // Initialize the barcode generator with the desired symbology and data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DatabarExpandedStacked, codeText))
        {
            // Configure DataBar-specific parameters
            // Set the number of columns to three
            generator.Parameters.Barcode.DataBar.Columns = 3;
            // Set the aspect ratio to eight (height-to-width)
            generator.Parameters.Barcode.DataBar.AspectRatio = 8;

            // Save the generated barcode as a BMP image
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}