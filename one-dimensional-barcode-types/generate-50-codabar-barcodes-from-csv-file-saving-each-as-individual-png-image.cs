// Title: Generate 50 Codabar barcodes from CSV and save as PNG
// Description: The example reads up to 50 Codabar values from a CSV file, creates a barcode for each, and stores the images as PNG files in a temporary folder.
// Category-Description: This sample belongs to the Aspose.BarCode generation category, demonstrating how to use BarcodeGenerator with EncodeTypes.Codabar to produce image files. Typical use cases include batch barcode creation from data sources such as CSV, Excel, or databases. Developers often need to configure barcode parameters (e.g., X‑dimension) and export to common image formats like PNG or JPEG.
// Prompt: Generate 50 Codabar barcodes from a CSV file, saving each as an individual PNG image.
// Tags: codabar, barcode, generation, png, csv, aspose.barcode, encode, file-io

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates batch generation of Codabar barcodes from a CSV file and saving each barcode as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Reads barcode data, creates images, and writes status to the console.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare CSV file path (temporary location). Create sample data if missing.
        // --------------------------------------------------------------------
        string csvPath = Path.Combine(Path.GetTempPath(), "codabar_data.csv");
        if (!File.Exists(csvPath))
        {
            // Create a sample CSV containing 50 Codabar values with start/stop symbols.
            using (var writer = new StreamWriter(csvPath))
            {
                for (int i = 1; i <= 50; i++)
                {
                    // Example format: A0001B, A0002B, etc.
                    string code = $"A{i:D4}B";
                    writer.WriteLine(code);
                }
            }
        }

        // --------------------------------------------------------------------
        // Read up to 50 lines from the CSV file.
        // --------------------------------------------------------------------
        string[] allLines = File.ReadAllLines(csvPath);
        int count = Math.Min(allLines.Length, 50);

        // --------------------------------------------------------------------
        // Create an output directory for the generated PNG images.
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "CodabarOutput_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // --------------------------------------------------------------------
        // Iterate through each barcode value, generate the image, and save it.
        // --------------------------------------------------------------------
        for (int i = 0; i < count; i++)
        {
            string codeText = allLines[i].Trim();
            if (string.IsNullOrEmpty(codeText))
                continue; // Skip empty lines.

            // Generate a Codabar barcode using the specified text.
            using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, codeText))
            {
                // Optional: set the module (X) size to 2 pixels for better readability.
                generator.Parameters.Barcode.XDimension.Pixels = 2f;

                // Build the output file path and save the barcode as a PNG image.
                string outPath = Path.Combine(outputDir, $"Codabar_{i + 1}.png");
                generator.Save(outPath, BarCodeImageFormat.Png);
            }
        }

        // --------------------------------------------------------------------
        // Inform the user about the number of generated images and their location.
        // --------------------------------------------------------------------
        Console.WriteLine($"Generated {count} Codabar PNG images in: {outputDir}");
    }
}