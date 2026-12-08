// Title: Decode multiple barcode types from a TIFF image and export results to CSV
// Description: Demonstrates loading a multi-page TIFF, scanning for both Code128 and QR barcodes using a combined DecodeType, and writing the findings to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader with multiple DecodeType values (via ScanSets) to detect different symbologies in a single image. Typical use cases include processing documents that contain mixed barcode types, extracting their data, and exporting it for downstream processing. Developers often need to combine DecodeType flags, iterate over results, and format output for reporting or integration.
// Prompt: Load a TIFF image, combine DecodeType.Code128 and DecodeType.QR via DecodeType.ScanSets, read both types, and export to mixed_output.csv.
// Tags: barcode, code128, qr, tiff, csv, aspose.barcode, barcodereader, decodetype, scansets

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads Code128 and QR barcodes from a TIFF file
/// and writes the results to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Path to the source TIFF image
        string imagePath = "sample.tif";

        // Verify that the image file exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return;
        }

        // Prepare CSV header and collection for result lines
        var csvLines = new List<string>();
        csvLines.Add("CodeType,CodeText,ReadingQuality");

        // Initialize BarCodeReader with both Code128 and QR decode types
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code128, DecodeType.QR))
        {
            // Iterate through all detected barcodes
            foreach (var result in reader.ReadBarCodes())
            {
                // Escape fields for CSV compliance and add to collection
                string line = $"{EscapeCsv(result.CodeTypeName)},{EscapeCsv(result.CodeText)},{result.ReadingQuality}";
                csvLines.Add(line);

                // Output each barcode to the console for immediate feedback
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }
        }

        // Write all collected CSV lines to the output file
        string csvPath = "mixed_output.csv";
        File.WriteAllLines(csvPath, csvLines);
        Console.WriteLine($"Results written to {csvPath}");
    }

    /// <summary>
    /// Escapes a string value for safe inclusion in a CSV file.
    /// </summary>
    /// <param name="value">The string to escape.</param>
    /// <returns>The escaped CSV field.</returns>
    static string EscapeCsv(string value)
    {
        if (value == null)
            return "";

        // Enclose in quotes if the value contains commas, quotes, or newlines
        if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
        {
            value = value.Replace("\"", "\"\"");
            return $"\"{value}\"";
        }
        return value;
    }
}