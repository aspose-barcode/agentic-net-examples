// Title: Generate GS1 Composite barcodes from CSV batch data
// Description: Reads a CSV file containing linear and 2D component strings, creates a GS1 Composite barcode for each record, and saves the images as PNG files.
// Category-Description: Demonstrates batch barcode generation using Aspose.BarCode. The example utilizes BarcodeGenerator, EncodeTypes, and GS1CompositeBar settings to produce GS1 Composite symbols. Typical use cases include bulk creation of product barcodes from data sources such as CSV, database exports, or ERP systems. Developers often need to configure component types, visual parameters, and output formats when automating barcode production.
// Prompt: Create a batch job that reads a CSV file and produces GS1 Composite barcodes for each record.
// Tags: gs1 composite, barcode generation, csv, batch processing, aspose.barcode, png

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates GS1 Composite barcodes from a CSV file in a batch process.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates temporary folders, prepares a sample CSV,
    /// reads each data row, generates a GS1 Composite barcode, and saves it as a PNG image.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for input and output
        string baseFolder = Path.Combine(Path.GetTempPath(), "GS1CompositeBatch_" + Guid.NewGuid().ToString("N"));
        string inputFolder = Path.Combine(baseFolder, "Input");
        string outputFolder = Path.Combine(baseFolder, "Output");
        Directory.CreateDirectory(inputFolder);
        Directory.CreateDirectory(outputFolder);

        // Prepare a sample CSV file (LinearComponent,TwoDComponent)
        string csvPath = Path.Combine(inputFolder, "data.csv");
        var csvLines = new List<string>
        {
            "LinearComponent,TwoDComponent",
            "(01)01234567890128,(21)ABC123",
            "(01)01234567890128,(10)LOT987",
            "(01)01234567890128,(17)230101",
            "(01)01234567890128,(30)001",
            "(01)01234567890128,(21)XYZ789"
        };
        File.WriteAllLines(csvPath, csvLines);

        // Verify that the CSV file exists before processing
        if (!File.Exists(csvPath))
        {
            Console.WriteLine("CSV file not found: " + csvPath);
            return;
        }

        // Read all lines from the CSV file
        string[] allLines = File.ReadAllLines(csvPath);
        if (allLines.Length <= 1)
        {
            Console.WriteLine("CSV file contains no data rows.");
            return;
        }

        // Process each data row (skip header at index 0)
        for (int i = 1; i < allLines.Length; i++)
        {
            string line = allLines[i];
            if (string.IsNullOrWhiteSpace(line))
                continue; // Skip empty lines

            // Split the line into linear and 2D components
            string[] parts = line.Split(',');
            if (parts.Length < 2)
            {
                Console.WriteLine($"Skipping malformed line {i + 1}: {line}");
                continue;
            }

            string linear = parts[0].Trim();
            string twoD = parts[1].Trim();

            // Combine linear and 2D parts with pipe separator as required by GS1 Composite format
            string codeText = $"{linear}|{twoD}";

            // Generate GS1 Composite barcode using Aspose.BarCode
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
            {
                // Optional visual settings
                generator.Parameters.Barcode.XDimension.Pixels = 2f;
                generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

                // Configure component types for the composite barcode
                generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;
                generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_C;
                generator.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

                // Save the generated barcode image to the output folder
                string outputPath = Path.Combine(outputFolder, $"barcode_{i}.png");
                generator.Save(outputPath, BarCodeImageFormat.Png);
                Console.WriteLine($"Generated barcode {i}: {outputPath}");
            }
        }

        Console.WriteLine("Batch processing completed.");
    }
}