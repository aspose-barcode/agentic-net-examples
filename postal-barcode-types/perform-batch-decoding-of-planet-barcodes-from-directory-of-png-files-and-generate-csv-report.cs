// Title: Batch decode Planet barcodes and generate CSV report
// Description: Demonstrates generating several Planet barcode images, decoding them in a batch, and writing the results to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It shows how to use BarcodeGenerator to create barcodes, BarCodeReader to decode them, and standard .NET I/O classes to produce a CSV report. Developers working with bulk barcode processing, quality analysis, or inventory automation commonly need these patterns.
// Prompt: Perform batch decoding of Planet barcodes from a directory of PNG files and generate a CSV report.
// Tags: planet, barcode, batch, decoding, csv, generation, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Generates a set of Planet barcodes, decodes them, and writes a CSV report containing
/// file name, decoded text, symbology name and reading quality.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates temporary barcode images, reads them,
    /// and produces a CSV file with the decoding results.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // 1. Create a unique temporary folder to store generated barcode images.
        // --------------------------------------------------------------------
        string imagesFolder = Path.Combine(Path.GetTempPath(), "BatchPlanet_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(imagesFolder);

        // --------------------------------------------------------------------
        // 2. Define sample texts that will be encoded as Planet barcodes.
        // --------------------------------------------------------------------
        List<string> sampleTexts = new List<string>
        {
            "123456",
            "9876543210",
            "5555555555",
            "000111222333",
            "999888777666"
        };

        // --------------------------------------------------------------------
        // 3. Generate PNG images for each sample text and collect file paths.
        // --------------------------------------------------------------------
        List<string> imageFiles = new List<string>();
        foreach (string text in sampleTexts)
        {
            string filePath = Path.Combine(imagesFolder, $"Planet_{text}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Planet, text))
            {
                // Adjust X-dimension for better visual quality.
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            imageFiles.Add(filePath);
        }

        // --------------------------------------------------------------------
        // 4. Prepare the CSV report file (placed outside the images folder).
        // --------------------------------------------------------------------
        string reportPath = Path.Combine(Path.GetTempPath(), "PlanetBatchReport_" + Guid.NewGuid().ToString("N") + ".csv");
        using (var writer = new StreamWriter(reportPath))
        {
            // Write CSV header.
            writer.WriteLine("FileName,CodeText,CodeTypeName,ReadingQuality");

            // ----------------------------------------------------------------
            // 5. Iterate over each generated image, decode it, and write a row.
            // ----------------------------------------------------------------
            foreach (string file in imageFiles)
            {
                if (!File.Exists(file))
                {
                    Console.WriteLine($"Warning: File not found - {file}");
                    continue;
                }

                try
                {
                    using (var reader = new BarCodeReader(file, DecodeType.Planet))
                    {
                        BarCodeResult[] results = reader.ReadBarCodes();

                        if (results.Length > 0)
                        {
                            // Use the first detected barcode (Planet symbology yields a single result).
                            BarCodeResult result = results[0];
                            string line = $"{Path.GetFileName(file)},{EscapeCsv(result.CodeText)},{EscapeCsv(result.CodeTypeName)},{result.ReadingQuality}";
                            writer.WriteLine(line);
                        }
                        else
                        {
                            // No barcode detected – write empty fields for this file.
                            string line = $"{Path.GetFileName(file)},,,";
                            writer.WriteLine(line);
                        }
                    }
                }
                catch (ArgumentException ex)
                {
                    // Handle cases where the image cannot be loaded or is invalid.
                    Console.WriteLine($"Warning: Unable to load image '{file}'. {ex.Message}");
                }
            }
        }

        Console.WriteLine($"CSV report generated at: {reportPath}");
    }

    // ------------------------------------------------------------------------
    // Helper: Simple CSV escaping for fields that may contain commas, quotes, or newlines.
    // ------------------------------------------------------------------------
    private static string EscapeCsv(string field)
    {
        if (field == null)
            return "";
        if (field.Contains(",") || field.Contains("\"") || field.Contains("\n"))
        {
            string escaped = field.Replace("\"", "\"\"");
            return $"\"{escaped}\"";
        }
        return field;
    }
}