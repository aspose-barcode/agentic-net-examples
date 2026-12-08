// Title: Batch generate Code39 barcodes from CSV and save as SVG files
// Description: Demonstrates how to read a list of Code39 values from a CSV file and generate individual SVG barcode images using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing batch processing of data sources. It uses the BarcodeGenerator class with EncodeTypes.Code39 and BarCodeImageFormat.Svg to create vector images. Typical scenarios include creating product labels, inventory tags, or any bulk barcode output from external data such as CSV files.
// Prompt: Batch generate Code39 barcodes from a CSV list and save each as an individual SVG file.
// Tags: code39, barcode, batch, csv, svg, generation, aspose.barcode

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates Code39 barcodes from a CSV file and saves each barcode as an individual SVG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Reads barcode data from a CSV, creates a temporary output folder,
    /// and generates SVG files for each Code39 value using Aspose.BarCode.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for output SVG files
        string outputFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Create a temporary CSV file with sample Code39 values
        string csvPath = Path.Combine(outputFolder, "codes.csv");
        var sampleLines = new List<string>
        {
            "CodeText",   // Header row
            "12345",
            "ABC-123",
            "HELLO",
            "CODE39",
            "TEST"
        };
        File.WriteAllLines(csvPath, sampleLines, Encoding.UTF8);

        // Read CSV and collect barcode texts, skipping the header row
        var codeTexts = new List<string>();
        using (var reader = new StreamReader(csvPath, Encoding.UTF8))
        {
            bool isFirstLine = true;
            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();
                if (string.IsNullOrWhiteSpace(line))
                    continue; // Skip empty lines

                if (isFirstLine)
                {
                    // Assume first line is header and ignore it
                    isFirstLine = false;
                    continue;
                }

                codeTexts.Add(line.Trim());
            }
        }

        // Generate a barcode SVG for each code text
        int index = 1;
        foreach (string code in codeTexts)
        {
            // Sanitize file name to avoid invalid characters
            string safeName = code;
            foreach (char c in Path.GetInvalidFileNameChars())
                safeName = safeName.Replace(c, '_');

            string svgPath = Path.Combine(outputFolder, $"barcode_{index}_{safeName}.svg");

            // Use BarcodeGenerator to create a Code39 barcode
            using (var generator = new BarcodeGenerator(EncodeTypes.Code39))
            {
                generator.SetCodeText(code, Encoding.UTF8);
                try
                {
                    // Save the barcode as an SVG file
                    generator.Save(svgPath, BarCodeImageFormat.Svg);
                    Console.WriteLine($"Saved: {svgPath}");
                }
                catch (Exception ex)
                {
                    // Handle evaluation license limitations or other errors
                    if (ex.Message.Contains("evaluation"))
                    {
                        Console.WriteLine("Evaluation license limitation: cannot save SVG for this symbology.");
                    }
                    else
                    {
                        Console.WriteLine($"Error generating barcode for '{code}': {ex.Message}");
                    }
                }
            }

            index++;
        }

        Console.WriteLine("Barcode generation completed.");
    }
}