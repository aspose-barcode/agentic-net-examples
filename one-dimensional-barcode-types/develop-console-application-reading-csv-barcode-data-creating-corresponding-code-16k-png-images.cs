// Title: Generate Code 16K barcodes from CSV data and save as PNG images
// Description: This example reads a CSV file containing plain‑text values, creates a Code 16K barcode for each entry, and writes the images to a temporary folder.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for the Code 16K symbology. It shows how to configure barcode parameters, process input from a CSV file, and save PNG output using the BarcodeGenerator class. Useful for developers who need to batch‑create high‑density linear barcodes for inventory, shipping, or labeling scenarios.
// Prompt: Develop console application reading CSV barcode data, creating corresponding Code 16K PNG images.
// Tags: code16k, barcode generation, csv input, png output, aspose.barcode, console app

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Console application that reads barcode texts from a CSV file,
/// generates Code 16K barcodes, and saves them as PNG images.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the program.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store the CSV file and generated images
        string tempDir = Path.Combine(Path.GetTempPath(), "Code16K_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Prepare a sample CSV file with barcode texts (one value per line)
        string csvPath = Path.Combine(tempDir, "data.csv");
        string[] sampleLines = new[] { "ABC123", "HELLO", "CODE16K" };
        File.WriteAllLines(csvPath, sampleLines);

        // Read all lines from the CSV file
        string[] lines = File.ReadAllLines(csvPath);
        int index = 1;

        // Process each non‑empty line and generate a barcode image
        foreach (string rawLine in lines)
        {
            string codeText = rawLine.Trim();
            if (string.IsNullOrEmpty(codeText))
                continue;

            // Define the output PNG file path for the current barcode
            string outPath = Path.Combine(tempDir, $"barcode_{index}.png");

            // Generate the Code 16K barcode with custom parameters
            using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, codeText))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 2f;               // Set module width
                generator.Parameters.Barcode.Code16K.AspectRatio = 10f;           // Adjust aspect ratio
                generator.Parameters.Barcode.Code16K.QuietZoneLeftCoef = 10;      // Left quiet zone
                generator.Parameters.Barcode.Code16K.QuietZoneRightCoef = 10;     // Right quiet zone
                generator.Save(outPath, BarCodeImageFormat.Png);                  // Save as PNG
            }

            Console.WriteLine($"Generated barcode {index}: {outPath}");
            index++;
        }

        Console.WriteLine($"All barcode images saved in: {tempDir}");
    }
}