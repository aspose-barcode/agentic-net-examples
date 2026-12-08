// Title: Generate Codabar barcodes in batch and save as TIFF files
// Description: Demonstrates how to iterate over a list of identifiers, create Codabar barcodes with start/stop symbol C, and write each image to a TIFF file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and Codabar parameters. Typical use cases include bulk creation of product or inventory barcodes, where a specific start/stop symbol is required. Developers often need to automate barcode creation for multiple items and store them in a common image format such as TIFF for printing or archival.
// Prompt: Batch process a list of identifiers, generate Codabar barcodes with start symbol C, and save each as a TIFF file.
// Tags: codabar, barcode generation, batch processing, tiff, aspose.barcode, encode types

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates batch generation of Codabar barcodes with start/stop symbol C and saves them as TIFF images.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates barcodes for a predefined list of identifiers and writes them to temporary files.
    /// </summary>
    static void Main()
    {
        // Define the list of identifiers to encode as barcodes
        List<string> identifiers = new List<string>
        {
            "12345",
            "67890",
            "ABCDEF",
            "987654321",
            "00112233"
        };

        // Create a unique temporary directory for the output TIFF files
        string outputDir = Path.Combine(Path.GetTempPath(), "CodabarBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Process each identifier, generate a barcode, and save it as a TIFF image
        foreach (string id in identifiers)
        {
            // Build the full file path for the current barcode image
            string filePath = Path.Combine(outputDir, $"Codabar_{id}.tiff");

            // Initialize the barcode generator with Codabar symbology and the current identifier
            using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, id))
            {
                // Set both the start and stop symbols to 'C' as required for this example
                generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.C;
                generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.C;

                // Save the generated barcode to the specified TIFF file
                generator.Save(filePath, BarCodeImageFormat.Tiff);
            }

            // Output a message indicating successful generation of the current barcode
            Console.WriteLine($"Generated barcode for '{id}' at '{filePath}'");
        }

        // Output the location of the directory containing all generated barcodes
        Console.WriteLine($"All barcodes saved to: {outputDir}");
    }
}