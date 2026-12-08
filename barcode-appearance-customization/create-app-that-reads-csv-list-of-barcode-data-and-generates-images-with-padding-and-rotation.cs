// Title: Generate barcode images from CSV with padding and rotation
// Description: Demonstrates reading a CSV file containing barcode symbology and data, then creating PNG images with uniform padding and a 45° rotation using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to programmatically create barcodes from external data sources. It highlights key API classes such as BarcodeGenerator, EncodeTypes, and BarCodeImageFormat, which developers commonly use for batch barcode creation, custom layout adjustments, and image export in various formats.
// Prompt: Create an app that reads a CSV list of barcode data and generates images with padding and rotation.
// Tags: barcode, symbology, generation, png, padding, rotation, aspose.barcode, csv

using System;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Reads barcode definitions from a CSV file and generates PNG images with padding and rotation.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a temporary workspace, writes sample CSV data,
    /// processes each line to generate a barcode image, and saves the results to an output folder.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for CSV and output images
        string baseFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(baseFolder);

        // Define the path for the sample CSV file
        string csvPath = Path.Combine(baseFolder, "data.csv");

        // Write sample CSV content: SymbologyName,CodeText
        File.WriteAllLines(csvPath, new[]
        {
            "Code128,HelloWorld",
            "QR,https://example.com",
            "DataMatrix,ASPOSE",
            "Pdf417,1234567890",
            "Aztec,SampleAztec"
        });

        // Create an output folder for the generated barcode images
        string outputFolder = Path.Combine(baseFolder, "output");
        Directory.CreateDirectory(outputFolder);

        // Read all lines from the CSV file
        string[] lines = File.ReadAllLines(csvPath);
        int index = 0;

        // Process each non‑empty line in the CSV
        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            // Split the line into symbology name and code text (max 2 parts)
            string[] parts = line.Split(new[] { ',' }, 2);
            if (parts.Length != 2)
                continue;

            string symbologyName = parts[0].Trim();
            string codeText = parts[1].Trim();

            // Resolve the symbology name to a BaseEncodeType using reflection
            FieldInfo field = typeof(EncodeTypes).GetField(symbologyName);
            if (field == null)
            {
                Console.WriteLine($"Unknown symbology: {symbologyName}");
                continue;
            }

            BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);

            // Generate the barcode with specified padding and rotation
            using (var generator = new BarcodeGenerator(encodeType, codeText))
            {
                // Apply 10‑pixel padding on all sides
                generator.Parameters.Barcode.Padding.Left.Pixels = 10f;
                generator.Parameters.Barcode.Padding.Top.Pixels = 10f;
                generator.Parameters.Barcode.Padding.Right.Pixels = 10f;
                generator.Parameters.Barcode.Padding.Bottom.Pixels = 10f;

                // Rotate the barcode image by 45 degrees
                generator.Parameters.RotationAngle = 45f;

                // Construct the output file path and save as PNG
                string imagePath = Path.Combine(outputFolder, $"barcode_{index}_{symbologyName}.png");
                generator.Save(imagePath, BarCodeImageFormat.Png);
                Console.WriteLine($"Generated: {imagePath}");
            }

            index++;
        }

        Console.WriteLine($"All barcodes saved to: {outputFolder}");
    }
}