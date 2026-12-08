// Title: Batch processing CSV files to generate Code 16K barcode images
// Description: Demonstrates how to read multiple CSV files from a directory, generate Code 16K barcodes for each line, and save them as PNG images.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating batch processing of input data files. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to create barcodes in bulk, a common requirement for inventory, shipping, or document automation scenarios. Developers often need to automate barcode creation from CSV or other data sources, and this snippet provides a clear pattern for such tasks.
// Prompt: Create batch job processing directory of CSV files, outputting Code 16K images.
// Tags: code16k, barcode, batch-processing, csv, image-output, png, aspose.barcode, generation

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates batch generation of Code 16K barcodes from CSV files.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates sample CSV files, reads each line, generates a barcode image, and writes output to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Create dedicated temporary input and output folders
        string inputFolder = Path.Combine(Path.GetTempPath(), "BatchInput_" + Guid.NewGuid().ToString("N"));
        string outputFolder = Path.Combine(Path.GetTempPath(), "BatchOutput_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(inputFolder);
        Directory.CreateDirectory(outputFolder);

        // Generate sample CSV files with barcode data
        var csvFiles = new List<string>();
        for (int i = 1; i <= 2; i++)
        {
            string csvPath = Path.Combine(inputFolder, $"Sample{i}.csv");
            File.WriteAllLines(csvPath, new[]
            {
                $"CODE16K_SAMPLE_{i}_A",
                $"CODE16K_SAMPLE_{i}_B",
                $"CODE16K_SAMPLE_{i}_C"
            });
            csvFiles.Add(csvPath);
        }

        int totalBarcodes = 0;

        // Process each CSV file
        foreach (string csvFile in csvFiles)
        {
            if (!File.Exists(csvFile))
            {
                Console.WriteLine($"File not found: {csvFile}");
                continue;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(csvFile);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to read {csvFile}: {ex.Message}");
                continue;
            }

            // Generate a barcode for each non‑empty line
            for (int lineIndex = 0; lineIndex < lines.Length; lineIndex++)
            {
                string codeText = lines[lineIndex].Trim();
                if (string.IsNullOrEmpty(codeText))
                    continue;

                string outputFileName = $"{Path.GetFileNameWithoutExtension(csvFile)}_Line{lineIndex + 1}.png";
                string outputPath = Path.Combine(outputFolder, outputFileName);

                try
                {
                    using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, codeText))
                    {
                        // Optional: customize module size and quiet zones
                        generator.Parameters.Barcode.XDimension.Pixels = 2f;
                        generator.Parameters.Barcode.Code16K.QuietZoneLeftCoef = 10;
                        generator.Parameters.Barcode.Code16K.QuietZoneRightCoef = 10;

                        // Save the generated barcode as a PNG image
                        generator.Save(outputPath, BarCodeImageFormat.Png);
                    }

                    totalBarcodes++;
                    Console.WriteLine($"Generated: {outputPath}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error generating barcode for '{codeText}' in {csvFile}: {ex.Message}");
                }
            }
        }

        // Summary of batch processing
        Console.WriteLine($"Batch processing completed. Total barcodes generated: {totalBarcodes}");
        Console.WriteLine($"Input folder: {inputFolder}");
        Console.WriteLine($"Output folder: {outputFolder}");
    }
}