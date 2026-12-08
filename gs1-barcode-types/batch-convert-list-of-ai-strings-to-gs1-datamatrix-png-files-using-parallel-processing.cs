// Title: Parallel Batch Conversion of GS1 AI Strings to DataMatrix PNG Images
// Description: Demonstrates how to generate GS1 DataMatrix barcodes from a list of AI strings and save them as PNG files using Aspose.BarCode with parallel processing.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating bulk creation of GS1 DataMatrix symbols. It uses the BarcodeGenerator class with EncodeTypes.GS1DataMatrix, configures X‑dimension, and saves images in PNG format. Developers needing high‑throughput barcode generation for inventory, logistics, or retail can adapt this pattern for parallel processing of large AI datasets.
// Prompt: Batch convert a list of AI strings to GS1 DataMatrix PNG files using parallel processing.
// Tags: gs1, datamatrix, barcode, generation, parallel processing, png, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an entry point for demonstrating parallel generation of GS1 DataMatrix barcodes
/// from a collection of AI strings and saving them as PNG files.
/// </summary>
class Program
{
    /// <summary>
    /// Generates GS1 DataMatrix PNG files for each AI string in the list using parallel processing.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the output files
        string outputFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Sample list of GS1 AI strings (must be GS1‑compatible)
        List<string> aiStrings = new List<string>
        {
            "(01)00123456789012(21)ABC123",
            "(01)12345678901231(10)LOT001",
            "(01)00012345678905(17)250101",
            "(01)98765432109876(30)9999",
            "(01)55555555555555(21)XYZ789"
        };

        // Process each AI string in parallel to maximize throughput
        Parallel.ForEach(aiStrings, aiText =>
        {
            try
            {
                // Generate a unique file name for each barcode image
                string fileName = $"GS1DataMatrix_{Guid.NewGuid().ToString("N")}.png";
                string filePath = Path.Combine(outputFolder, fileName);

                // Initialize the barcode generator with GS1 DataMatrix encoding and the AI text
                using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, aiText))
                {
                    // Set the X‑dimension (module size) to 2 pixels for better readability
                    generator.Parameters.Barcode.XDimension.Pixels = 2f;

                    // Save the generated barcode as a PNG image
                    generator.Save(filePath, BarCodeImageFormat.Png);
                }

                Console.WriteLine($"Generated: {filePath}");
            }
            catch (Exception ex)
            {
                // Log any errors that occur during barcode generation
                Console.WriteLine($"Error processing '{aiText}': {ex.Message}");
            }
        });

        Console.WriteLine("Batch conversion completed.");
        Console.WriteLine($"All files are located in: {outputFolder}");
    }
}