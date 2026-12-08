// Title: Read barcodes with high‑performance settings and export confidence to CSV
// Description: Loads a barcode image, applies high‑performance quality settings with minimal X‑dimension, reads all supported barcodes, and writes their confidence values to a CSV file.
// Category-Description: This example demonstrates Aspose.BarCode barcode recognition with performance‑tuned QualitySettings. It uses the BarCodeReader class together with QualitySettings, XDimensionMode, and MinimalXDimension to control scanning accuracy and speed. Typical scenarios include bulk barcode processing, confidence analysis, and exporting results for reporting or downstream data pipelines.
// Prompt: Load a barcode image, assign QualitySettings.HighPerformance, set XDimension to XDimensionMode.UseMinimalXDimension, set MinimalXDimension to 1.5, read barcodes, and save confidence list to CSV.
// Tags: barcode, recognition, confidence, csv, highperformance, xdimension, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates loading a barcode image, configuring high‑performance quality settings,
/// reading all supported barcodes, and exporting their confidence data to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs the barcode reading and CSV export workflow.
    /// </summary>
    static void Main()
    {
        // Paths for input image and output CSV
        string imagePath = "barcode.png";
        string csvPath = "barcode_confidence.csv";

        // Verify that the source image exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize the barcode reader for all supported symbologies
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Apply the high‑performance preset to speed up processing
            reader.QualitySettings = QualitySettings.HighPerformance;

            // Configure X‑dimension handling to use the minimal allowed value
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            reader.QualitySettings.MinimalXDimension = 1.5f;

            // Perform the actual barcode detection
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write the detection results, including confidence, to a CSV file
            using (var writer = new StreamWriter(csvPath, false))
            {
                writer.WriteLine("CodeText,CodeTypeName,ReadingQuality");
                foreach (var result in results)
                {
                    string line = $"{EscapeCsv(result.CodeText)},{EscapeCsv(result.CodeTypeName)},{result.ReadingQuality}";
                    writer.WriteLine(line);
                }
            }

            Console.WriteLine($"Processed {results.Length} barcode(s). Confidence data saved to {csvPath}");
        }
    }

    // Helper method to escape CSV fields according to RFC 4180
    static string EscapeCsv(string value)
    {
        if (value == null)
            return "";
        if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
        {
            string escaped = value.Replace("\"", "\"\"");
            return $"\"{escaped}\"";
        }
        return value;
    }
}