// Title: Batch generate GS1 Code 128 barcodes from CSV data
// Description: Demonstrates how to read AI strings from a CSV file and create individual GS1 Code 128 barcode images in PNG format.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator with EncodeTypes.GS1Code128. It illustrates typical batch processing tasks such as reading input data, configuring barcode parameters, and saving images, which developers often need when integrating barcode creation into automated workflows or data pipelines.
// Prompt: Batch generate GS1 Code 128 barcodes from a CSV list of AI strings and output PNG files.
// Tags: barcode, gs1code128, csv, batch, png, generation, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates batch generation of GS1 Code 128 barcodes from a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads AI strings from a temporary CSV, generates PNG barcodes, and saves them to an output folder.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the batch process
        string baseTempPath = Path.Combine(Path.GetTempPath(), "GS1Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(baseTempPath);

        // Prepare a CSV file with sample GS1 Code 128 AI strings
        string csvPath = Path.Combine(baseTempPath, "input.csv");
        using (var writer = new StreamWriter(csvPath))
        {
            writer.WriteLine("(01)12345678901231(21)ABC123");
            writer.WriteLine("(01)00123456789012(10)LOT001");
            writer.WriteLine("(01)00012345678901(17)250101");
            writer.WriteLine("(01)98765432109876(30)9876");
            writer.WriteLine("(01)55555555555555(21)XYZ");
        }

        // Verify CSV existence
        if (!File.Exists(csvPath))
        {
            Console.WriteLine("CSV file not found: " + csvPath);
            return;
        }

        // Create output folder for PNG files
        string outputFolder = Path.Combine(baseTempPath, "Barcodes");
        Directory.CreateDirectory(outputFolder);

        // Read each line from CSV and generate a GS1 Code 128 barcode
        string[] lines = File.ReadAllLines(csvPath);
        int index = 1;
        foreach (string rawLine in lines)
        {
            string codeText = rawLine.Trim();
            if (string.IsNullOrEmpty(codeText))
                continue;

            string outputPath = Path.Combine(outputFolder, $"barcode_{index}.png");
            try
            {
                // Initialize generator with GS1 Code 128 symbology and the AI string
                using (var generator = new BarcodeGenerator(EncodeTypes.GS1Code128, codeText))
                {
                    // Optional: set module size (pixel width of the smallest bar)
                    generator.Parameters.Barcode.XDimension.Pixels = 2f;
                    // Save the generated barcode as a PNG image
                    generator.Save(outputPath, BarCodeImageFormat.Png);
                }
                Console.WriteLine($"Generated barcode {index}: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to generate barcode for line {index}: {ex.Message}");
            }
            index++;
        }

        Console.WriteLine("Batch generation completed. Output folder: " + outputFolder);
    }
}