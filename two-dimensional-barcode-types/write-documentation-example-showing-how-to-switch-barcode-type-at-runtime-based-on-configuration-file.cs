// Title: Runtime Barcode Type Switching via Configuration File
// Description: Demonstrates reading a configuration file to select barcode symbology at runtime and generating PNG images using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to dynamically choose a barcode type based on external data. It uses EncodeTypes, BarcodeGenerator, and BarCodeImageFormat classes, a common scenario for applications that need to produce different barcode symbologies without recompiling.
// Prompt: Write documentation example showing how to switch barcode type at runtime based on configuration file.
// Tags: barcode symbology, runtime, configuration, aspose.barcode, generation, png

using System;
using System.IO;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates dynamic barcode generation based on a simple configuration file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads configuration, resolves symbology names, and creates barcode images.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for all generated files
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Path to the configuration file that maps symbology names to data strings
        string configPath = Path.Combine(outputDir, "config.txt");

        // If the config file does not exist, write a sample file with two entries
        if (!File.Exists(configPath))
        {
            string[] sampleLines =
            {
                "Code128;Hello123",
                "QR;https://example.com"
            };
            File.WriteAllLines(configPath, sampleLines);
        }

        // Read all non‑empty lines from the configuration file
        string[] lines = File.ReadAllLines(configPath);
        int index = 0;

        foreach (string line in lines)
        {
            // Skip blank lines to avoid processing errors
            if (string.IsNullOrWhiteSpace(line))
                continue;

            // Expected format: SymbologyName;DataToEncode
            string[] parts = line.Split(';');
            if (parts.Length != 2)
            {
                Console.WriteLine($"Invalid config line: {line}");
                continue;
            }

            string symbologyName = parts[0].Trim();
            string codeText = parts[1].Trim();

            // Use reflection to map the symbology name to an EncodeTypes field
            FieldInfo field = typeof(EncodeTypes).GetField(symbologyName);
            if (field == null)
            {
                Console.WriteLine($"Unknown symbology: {symbologyName}");
                continue;
            }

            BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);

            // Build the output file name and generate the barcode image
            string outputPath = Path.Combine(outputDir, $"{symbologyName}_{index}.png");
            using (var generator = new BarcodeGenerator(encodeType, codeText))
            {
                generator.Parameters.Barcode.BarColor = Color.Black;
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            Console.WriteLine($"Generated {symbologyName} barcode at: {outputPath}");
            index++;
        }

        Console.WriteLine("Barcode generation completed.");
    }
}