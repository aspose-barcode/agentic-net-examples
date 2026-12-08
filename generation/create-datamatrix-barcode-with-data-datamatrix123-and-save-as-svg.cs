// Title: Create DataMatrix barcode and save as SVG
// Description: Demonstrates generating a DataMatrix barcode with the text "DataMatrix123" and exporting it to an SVG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DataMatrix to produce vector graphics output. Typical use cases include creating scalable barcodes for web or print, where SVG format preserves quality at any size. Developers often need to generate barcodes programmatically and save them in formats like PNG, JPEG, or SVG using the Save method.
// Prompt: Create a DataMatrix barcode with data "DataMatrix123" and save as SVG.
// Tags: datamatrix, barcode, generation, svg, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a DataMatrix barcode and saving it as an SVG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and handles possible licensing errors.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output SVG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrix.svg");

        // Initialize the barcode generator with DataMatrix symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "DataMatrix123"))
        {
            try
            {
                // Save the generated barcode as an SVG image.
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Detect licensing issues specific to SVG export and provide a clear message.
                if (ex.Message.Contains("evaluation", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("A valid license is required for SVG export of DataMatrix barcode.");
                }
                else
                {
                    Console.WriteLine($"Error saving barcode: {ex.Message}");
                }
            }
        }
    }
}