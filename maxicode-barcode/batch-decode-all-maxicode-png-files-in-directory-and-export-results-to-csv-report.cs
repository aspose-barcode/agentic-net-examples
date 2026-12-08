// Title: Batch decode MaxiCode PNG files and generate CSV report
// Description: Demonstrates generating sample MaxiCode barcodes, decoding them in bulk, and exporting the results to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode batch processing category, showcasing how to use BarcodeGenerator for barcode creation, BarCodeReader for multi‑type recognition, and standard .NET I/O for reporting. Typical use cases include automated scanning of large image sets, validation pipelines, and data extraction for downstream systems. Developers often need to generate test images, read multiple files efficiently, and produce structured outputs such as CSV.
// Prompt: Batch decode all MaxiCode PNG files in a directory and export the results to a CSV report.
// Tags: maxicode, barcode, batch, csv, generation, recognition, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that creates sample MaxiCode PNG images, decodes them in a batch,
/// and writes the decoding results to a CSV report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the batch operation
        string tempFolder = Path.Combine(Path.GetTempPath(), "BatchMaxiCode_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate sample MaxiCode PNG files
        List<string> barcodeFiles = new List<string>();
        for (int i = 1; i <= 5; i++)
        {
            string filePath = Path.Combine(tempFolder, $"maxicode_{i}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, $"Sample MaxiCode {i}"))
            {
                // Set X-dimension for better image quality
                generator.Parameters.Barcode.XDimension.Point = 2f;
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            barcodeFiles.Add(filePath);
        }

        // Prepare CSV report file
        string csvPath = Path.Combine(tempFolder, "MaxiCodeReport.csv");
        using (var writer = new StreamWriter(csvPath, false, System.Text.Encoding.UTF8))
        {
            // Write CSV header
            writer.WriteLine("FileName,CodeText,Symbology");

            // Process each generated barcode image
            foreach (string file in barcodeFiles)
            {
                if (!File.Exists(file))
                {
                    Console.WriteLine($"File not found: {file}");
                    continue;
                }

                try
                {
                    // Initialize reader for all supported barcode types
                    using (var reader = new BarCodeReader(file, DecodeType.AllSupportedTypes))
                    {
                        var results = reader.ReadBarCodes();

                        // If no barcode detected, write empty fields
                        if (results.Length == 0)
                        {
                            writer.WriteLine($"{Path.GetFileName(file)},,");
                        }
                        else
                        {
                            // Write each detected barcode to the CSV
                            foreach (var result in results)
                            {
                                string codeText = result.CodeText?.Replace("\"", "\"\"") ?? "";
                                string symbology = result.CodeType?.ToString() ?? "";
                                writer.WriteLine($"{Path.GetFileName(file)},{codeText},{symbology}");
                            }
                        }
                    }
                }
                catch (ArgumentException ex)
                {
                    // Handle file read errors gracefully
                    Console.WriteLine($"Failed to read '{file}': {ex.Message}");
                    writer.WriteLine($"{Path.GetFileName(file)},,");
                }
            }
        }

        Console.WriteLine($"CSV report generated at: {csvPath}");
    }
}