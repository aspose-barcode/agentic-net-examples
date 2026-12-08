// Title: Generate Planet Barcodes from CSV and Save as PNG
// Description: Demonstrates reading numeric values from a CSV file, creating Planet symbology barcodes for each value, and saving them as PNG images.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It showcases the use of BarcodeGenerator with EncodeTypes.Planet, configuring barcode parameters, and exporting images via BarCodeImageFormat. Typical use cases include batch barcode creation for inventory, shipping, or tracking systems where input data is stored in CSV files. Developers often need to automate barcode production, customize dimensions, and handle numeric validation, which this sample illustrates.
// Prompt: Generate a batch of Planet barcodes from a CSV list of numeric values, saving each as PNG.
// Tags: planet, barcode, generation, csv, png, aspose.barcode, encode-types, image-output

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that reads numeric values from a CSV file,
/// generates Planet barcodes for each value, and saves them as PNG images.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Performs file preparation, CSV parsing,
    /// barcode generation, and output handling.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo
        string baseFolder = Path.Combine(Path.GetTempPath(), "PlanetBarcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(baseFolder);

        // Prepare a sample CSV file with numeric values
        string csvPath = Path.Combine(baseFolder, "values.csv");
        var sampleValues = new List<string> { "123456", "987654321", "555555", "00112233", "9999999999" };
        File.WriteAllLines(csvPath, sampleValues);

        // Output folder for generated PNG files
        string outputFolder = Path.Combine(baseFolder, "Output");
        Directory.CreateDirectory(outputFolder);

        // Verify that the CSV file exists before processing
        if (!File.Exists(csvPath))
        {
            Console.WriteLine($"CSV file not found: {csvPath}");
            return;
        }

        // Read all lines from the CSV file
        string[] lines = File.ReadAllLines(csvPath);
        int index = 1;

        // Process each line, generate a barcode, and save it as PNG
        foreach (string rawLine in lines)
        {
            string codeText = rawLine.Trim();

            // Skip empty lines
            if (string.IsNullOrEmpty(codeText))
                continue;

            // Ensure the code text contains only digits; skip otherwise
            foreach (char c in codeText)
            {
                if (!char.IsDigit(c))
                {
                    Console.WriteLine($"Skipping non-numeric value: {codeText}");
                    goto ContinueLoop;
                }
            }

            // Build the output file path with a zero‑padded index
            string outputPath = Path.Combine(outputFolder, $"Planet_{index:D3}.png");

            // Generate the Planet barcode using Aspose.BarCode
            using (var generator = new BarcodeGenerator(EncodeTypes.Planet, codeText))
            {
                // Optional: set module size (X‑dimension) in pixels
                generator.Parameters.Barcode.XDimension.Pixels = 4f;

                // Save the barcode image as PNG
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            Console.WriteLine($"Generated: {outputPath}");

        ContinueLoop:
            index++;
        }

        Console.WriteLine("Barcode generation completed.");
    }
}