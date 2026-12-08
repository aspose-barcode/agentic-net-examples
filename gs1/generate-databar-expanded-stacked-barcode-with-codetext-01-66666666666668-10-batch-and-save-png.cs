// Title: Generate DataBar Expanded Stacked barcode and save as PNG
// Description: Creates a DataBar Expanded Stacked barcode with the specified GS1 application identifiers and saves it as a PNG image file.
// Category-Description: This example demonstrates how to use Aspose.BarCode's generation API (BarcodeGenerator, EncodeTypes, BarCodeImageFormat) to produce a DataBar Expanded Stacked symbology. Typical scenarios include product labeling, inventory tracking, and retail checkout where GS1 data (e.g., GTIN and batch number) must be encoded. Developers working with barcode creation often need to configure visual parameters and export the result to common image formats.
// Prompt: Generate DataBar Expanded Stacked barcode with CodeText "(01)66666666666668(10)BATCH" and save PNG.
// Tags: databar, expanded stacked, barcode, generation, png, aspose.barcode, encode types

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creation of a DataBar Expanded Stacked barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name
        string outputPath = "DatabarExpandedStacked.png";

        // Initialize the barcode generator with the desired symbology and code text
        using (var generator = new BarcodeGenerator(EncodeTypes.DatabarExpandedStacked, "(01)66666666666668(10)BATCH"))
        {
            // Optional: increase the module size for better visual clarity
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}