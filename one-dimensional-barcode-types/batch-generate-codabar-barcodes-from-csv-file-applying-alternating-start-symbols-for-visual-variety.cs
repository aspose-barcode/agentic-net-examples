// Title: Batch generate Codabar barcodes from CSV with alternating start symbols
// Description: This example reads a CSV file containing data strings and creates Codabar barcode images, alternating the start/stop symbols to add visual variety.
// Category-Description: Demonstrates Aspose.BarCode generation for Codabar symbology, using BarcodeGenerator, EncodeTypes, and CodabarSymbol classes. Typical scenarios include bulk barcode creation from data sources such as CSV files for inventory, shipping, or ticketing systems. Developers often need to automate image output in formats like PNG while customizing barcode parameters.
// Prompt: Batch generate Codabar barcodes from a CSV file, applying alternating start symbols for visual variety.
// Tags: codabar, barcode, batch, csv, generation, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Provides an example of batch generating Codabar barcodes from a CSV file,
/// applying alternating start/stop symbols for each barcode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a temporary folder, writes sample CSV data,
    /// reads each line, generates a Codabar barcode with alternating symbols,
    /// and saves the images as PNG files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the CSV file and generated barcode images
        string baseFolder = Path.Combine(Path.GetTempPath(), "CodabarBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(baseFolder);
        string csvPath = Path.Combine(baseFolder, "data.csv");
        string outputFolder = Path.Combine(baseFolder, "Barcodes");
        Directory.CreateDirectory(outputFolder);

        // Write sample CSV data (one data field per line)
        string[] sampleData = { "12345", "67890", "24680", "13579", "112233" };
        using (var writer = new StreamWriter(csvPath))
        {
            foreach (var line in sampleData)
            {
                writer.WriteLine(line);
            }
        }

        // Verify that the CSV file exists before attempting to read it
        if (!File.Exists(csvPath))
        {
            Console.WriteLine("CSV file not found.");
            return;
        }

        // Read all lines from the CSV file
        string[] lines = File.ReadAllLines(csvPath);
        // Define the set of Codabar start/stop symbols to cycle through
        CodabarSymbol[] symbols = { CodabarSymbol.A, CodabarSymbol.B, CodabarSymbol.C, CodabarSymbol.D };

        // Process each line and generate a corresponding barcode image
        for (int i = 0; i < lines.Length; i++)
        {
            string data = lines[i].Trim();
            if (string.IsNullOrEmpty(data))
                continue; // Skip empty lines

            // Select a start/stop symbol based on the current index to achieve alternation
            CodabarSymbol symbol = symbols[i % symbols.Length];
            // Build the full barcode text including start and stop symbols
            string codeText = $"{symbol}{data}{symbol}";

            // Initialize the barcode generator with Codabar symbology and the composed text
            using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, codeText))
            {
                // Apply the selected start/stop symbol to the generator parameters
                generator.Parameters.Barcode.Codabar.StartSymbol = symbol;
                generator.Parameters.Barcode.Codabar.StopSymbol = symbol;

                // Optional: set the module (X) dimension for better image resolution
                generator.Parameters.Barcode.XDimension.Pixels = 2f;

                // Construct a unique file name for the output image
                string fileName = $"barcode_{i + 1}_{symbol}.png";
                string filePath = Path.Combine(outputFolder, fileName);
                // Save the barcode as a PNG image
                generator.Save(filePath, BarCodeImageFormat.Png);
                Console.WriteLine($"Generated: {filePath}");
            }
        }

        Console.WriteLine("Batch generation completed.");
    }
}