// Title: Batch generation of MaxiCode Mode 2 barcodes from CSV
// Description: Demonstrates how to read address data from a CSV file and generate a series of MaxiCode Mode 2 barcodes, saving each as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as MaxiCode. It showcases the use of ComplexBarcodeGenerator, MaxiCodeCodetextMode2, and MaxiCodeStructuredSecondMessage to create postal barcodes. Developers often need to automate bulk barcode creation for shipping, logistics, or mailing applications, and this snippet provides a template for reading input data, handling validation, and producing image files in batch.
// Prompt: Implement batch generation of MaxiCode Mode 2 barcodes from a CSV file containing primary and secondary data rows.
// Tags: maxicode, barcode, batch, csv, generation, aspose.barcode, complexbarcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that reads a CSV file containing postal information and generates
/// a MaxiCode Mode 2 barcode for each record, storing the images in a temporary folder.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Performs the batch barcode generation workflow.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Create a dedicated temporary folder for the batch process
        string batchFolder = Path.Combine(Path.GetTempPath(), "MaxiCodeBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(batchFolder);

        // Path to the sample CSV file
        string csvPath = Path.Combine(batchFolder, "data.csv");

        // Write a small sample CSV (PostalCode,CountryCode,ServiceCategory,Line1,Line2,Line3,Year)
        using (var writer = new StreamWriter(csvPath))
        {
            writer.WriteLine("524032140,56,999,634 ALPHA DRIVE,PITTSBURGH,PA,99");
            writer.WriteLine("524032141,56,999,123 BETA STREET,NEW YORK,NY,20");
            writer.WriteLine("524032142,56,999,789 GAMMA AVE,CHICAGO,IL,45");
        }

        // Verify CSV existence
        if (!File.Exists(csvPath))
        {
            Console.WriteLine("CSV file not found: " + csvPath);
            return;
        }

        // Read CSV and generate MaxiCode Mode 2 barcodes
        var generatedFiles = new List<string>();
        int lineNumber = 0;

        using (var reader = new StreamReader(csvPath))
        {
            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();
                lineNumber++;

                // Skip empty lines
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                // Split the CSV line into columns
                string[] parts = line.Split(',');

                // Validate column count
                if (parts.Length < 7)
                {
                    Console.WriteLine($"Skipping line {lineNumber}: insufficient columns.");
                    continue;
                }

                // Extract and validate individual fields
                string postalCode = parts[0].Trim();

                if (!int.TryParse(parts[1].Trim(), out int countryCode))
                {
                    Console.WriteLine($"Skipping line {lineNumber}: invalid CountryCode.");
                    continue;
                }

                if (!int.TryParse(parts[2].Trim(), out int serviceCategory))
                {
                    Console.WriteLine($"Skipping line {lineNumber}: invalid ServiceCategory.");
                    continue;
                }

                string line1 = parts[3].Trim();
                string line2 = parts[4].Trim();
                string line3 = parts[5].Trim();

                if (!int.TryParse(parts[6].Trim(), out int year))
                {
                    Console.WriteLine($"Skipping line {lineNumber}: invalid Year.");
                    continue;
                }

                // Build structured second message (address lines and year)
                var secondMessage = new MaxiCodeStructuredSecondMessage();
                secondMessage.Add(line1);
                secondMessage.Add(line2);
                secondMessage.Add(line3);
                secondMessage.Year = year;

                // Assemble the MaxiCode codetext for Mode 2
                var codetext = new MaxiCodeCodetextMode2
                {
                    PostalCode = postalCode,
                    CountryCode = countryCode,
                    ServiceCategory = serviceCategory,
                    SecondMessage = secondMessage
                };

                // Define output file path for the generated barcode image
                string outputPath = Path.Combine(batchFolder, $"MaxiCode_{lineNumber}.png");

                // Generate and save the barcode
                try
                {
                    using (var generator = new ComplexBarcodeGenerator(codetext))
                    {
                        generator.Save(outputPath, BarCodeImageFormat.Png);
                    }

                    generatedFiles.Add(outputPath);
                    Console.WriteLine($"Generated barcode for line {lineNumber}: {outputPath}");
                }
                catch (BarCodeException ex)
                {
                    Console.WriteLine($"Failed to generate barcode for line {lineNumber}: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected error on line {lineNumber}: {ex.Message}");
                }
            }
        }

        // Output summary of generated files
        Console.WriteLine();
        Console.WriteLine("Batch generation completed. Generated files:");
        foreach (var file in generatedFiles)
        {
            Console.WriteLine(file);
        }
    }
}