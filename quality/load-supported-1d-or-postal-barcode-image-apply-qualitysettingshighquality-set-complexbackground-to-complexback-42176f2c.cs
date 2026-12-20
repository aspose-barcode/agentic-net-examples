// Title: Read Barcode with High Quality Settings and Export Reading Quality to CSV
// Description: Demonstrates loading a barcode image, applying high‑quality recognition settings with complex background handling, reading all supported symbologies, and writing each result’s reading quality to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to configure QualitySettings (including ComplexBackgroundMode) for optimal reading of 1D and postal barcodes. It shows using BarCodeReader, DecodeType, and exporting results, a common task for developers needing detailed read quality metrics in batch processing or reporting scenarios.
// Prompt: Load a supported 1D or postal barcode image, apply QualitySettings.HighQuality, set ComplexBackground to ComplexBackgroundMode.Enabled, read barcodes, and save CSV of reading quality per result.
// Tags: barcode,recognition,highquality,complexbackground,csv,aspnet,aspose.barcode,code128,readingquality

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a barcode, reads it with high‑quality settings,
/// and exports the reading quality of each result to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for generated files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the barcode image and the CSV report
        string barcodePath = Path.Combine(tempFolder, "sample.png");
        string csvPath = Path.Combine(tempFolder, "reading_quality.csv");

        // Generate a sample Code128 barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Initialize the barcode reader with all supported decode types
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
        {
            // Apply high‑quality recognition settings
            reader.QualitySettings = QualitySettings.HighQuality;
            // Enable complex background handling to improve detection on noisy images
            reader.QualitySettings.ComplexBackground = ComplexBackgroundMode.Enabled;

            // Perform the barcode reading operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write the reading results and their quality metrics to a CSV file
            using (var writer = new StreamWriter(csvPath))
            {
                writer.WriteLine("CodeText,CodeTypeName,ReadingQuality");
                foreach (BarCodeResult result in results)
                {
                    string line = $"{EscapeCsv(result.CodeText)},{EscapeCsv(result.CodeTypeName)},{result.ReadingQuality}";
                    writer.WriteLine(line);
                }
            }

            Console.WriteLine($"Read {results.Length} barcode(s). CSV saved to: {csvPath}");
        }
    }

    // Simple CSV escaping for fields containing commas, quotes, or line breaks
    static string EscapeCsv(string field)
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