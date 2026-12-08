// Title: Generate MaxiCode barcodes in batch for product identifiers
// Description: Demonstrates how to create MaxiCode barcodes for a collection of product IDs and save them as PNG files.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator with EncodeTypes.MaxiCode. It illustrates typical batch processing scenarios where developers need to produce multiple barcodes for inventory or shipping labels, covering key classes like BarcodeGenerator, EncodeTypes, and BarCodeImageFormat. Ideal for developers looking for code patterns to automate barcode creation in .NET applications.
// Prompt: Develop a batch process that generates MaxiCode barcodes for a list of product identifiers.
// Tags: maxicode, barcode generation, batch processing, png output, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates batch generation of MaxiCode barcodes for a list of product identifiers.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a temporary output folder, iterates over product IDs,
    /// creates a MaxiCode barcode for each, saves as PNG, and logs the results.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the generated barcode images
        string outputFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // List of product identifiers to encode as MaxiCode barcodes
        List<string> productIds = new List<string>
        {
            "PROD001",
            "PROD002",
            "PROD003",
            "PROD004",
            "PROD005"
        };

        // Process each product identifier
        foreach (string id in productIds)
        {
            // Determine the full file path for the PNG output
            string filePath = Path.Combine(outputFolder, $"{id}.png");
            try
            {
                // Initialize the barcode generator for MaxiCode with the current identifier
                using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, id))
                {
                    // Set barcode visual parameters
                    generator.Parameters.Barcode.XDimension.Pixels = 10f;          // Size of a single module
                    generator.Parameters.Barcode.MaxiCode.AspectRatio = 1f;      // Square aspect ratio

                    // Save the generated barcode as a PNG image
                    generator.Save(filePath, BarCodeImageFormat.Png);
                }

                // Log successful generation
                Console.WriteLine($"Generated barcode for {id} at {filePath}");
            }
            catch (Exception ex)
            {
                // Log any errors that occur during generation
                Console.WriteLine($"Failed to generate barcode for {id}: {ex.Message}");
            }
        }

        // Indicate that the batch processing has finished
        Console.WriteLine("Batch processing completed.");
    }
}