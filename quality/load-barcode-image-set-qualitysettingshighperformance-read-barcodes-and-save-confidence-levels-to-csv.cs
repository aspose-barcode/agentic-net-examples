// Title: Read barcodes with high‑performance settings and export confidence data to CSV
// Description: Demonstrates loading a barcode image, configuring Aspose.BarCode for high‑performance recognition, extracting barcode data with confidence scores, and writing the results to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode reading and analysis category. It showcases the BarCodeReader class, QualitySettings for performance tuning, and typical post‑processing such as exporting recognition results (code type, text, confidence, reading quality) to a CSV format. Developers often need to batch‑process images, adjust recognition speed, and persist confidence metrics for reporting or validation purposes.
// Prompt: Load a barcode image, set QualitySettings.HighPerformance, read barcodes, and save confidence levels to CSV.
// Tags: barcode, reading, confidence, csv, highperformance, aspose.barcode, barcodereader, qualitysettings

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading barcodes from an image with high‑performance settings and exporting confidence data to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Loads the image, configures the reader, extracts barcode results, and writes them to a CSV file.
    /// </summary>
    static void Main()
    {
        // Build the full path to the sample barcode image.
        string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "sample_barcode.png");

        // Verify that the image file exists before proceeding.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Determine the CSV output path in the same directory as the image.
        string csvPath = Path.Combine(Path.GetDirectoryName(imagePath) ?? Directory.GetCurrentDirectory(), "barcode_confidence.csv");

        // Initialize the barcode reader for all supported symbologies.
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Configure the reader for high‑performance recognition.
            reader.QualitySettings = QualitySettings.HighPerformance;

            // Perform the barcode detection and retrieve all results.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write the recognition results, including confidence, to a CSV file.
            using (StreamWriter writer = new StreamWriter(csvPath, false))
            {
                // CSV header.
                writer.WriteLine("CodeTypeName,CodeText,Confidence,ReadingQuality");

                // Iterate through each detected barcode and output a CSV line.
                foreach (BarCodeResult result in results)
                {
                    string line = $"{EscapeCsv(result.CodeTypeName)},{EscapeCsv(result.CodeText)},{result.Confidence},{result.ReadingQuality}";
                    writer.WriteLine(line);
                }
            }

            // Inform the user about the processing outcome.
            Console.WriteLine($"Processed {results.Length} barcode(s). Confidence data saved to: {csvPath}");
        }
    }

    /// <summary>
    /// Escapes a string for safe inclusion in a CSV file.
    /// </summary>
    /// <param name="value">The string value to escape.</param>
    /// <returns>An escaped CSV field.</returns>
    static string EscapeCsv(string value)
    {
        if (value == null)
            return "";
        if (value.Contains(",") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
        {
            string escaped = value.Replace("\"", "\"\"");
            return $"\"{escaped}\"";
        }
        return value;
    }
}