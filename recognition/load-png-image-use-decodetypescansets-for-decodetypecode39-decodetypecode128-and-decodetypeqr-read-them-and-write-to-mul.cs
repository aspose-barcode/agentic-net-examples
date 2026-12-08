// Title: Read multiple barcode symbologies from PNG and export to CSV
// Description: This example loads a PNG image, scans for Code 39, Code 128, and QR Code barcodes, and writes the decoded results to a CSV file.
// Category-Description: Demonstrates barcode recognition using Aspose.BarCode's BarCodeReader. The example shows how to configure DecodeType to scan specific symbologies, iterate over detection results, and export data for downstream processing. Developers working with inventory, document automation, or mobile scanning often need to read multiple barcode types from a single image and store the information in a structured format such as CSV.
// Prompt: Load a PNG image, use DecodeType.ScanSets for DecodeType.Code39, DecodeType.Code128, and DecodeType.QR, read them, and write to multi_symbology.csv.
// Tags: barcode symbology,recognition,csv output,aspose.barcode,decode type,code39,code128,qr,c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading multiple barcode symbologies from an image and exporting results to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the image, reads supported barcodes, and writes results to a CSV file.
    /// </summary>
    static void Main()
    {
        // Path to the source PNG image
        string imagePath = "sample.png";

        // Verify that the image file exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Path for the output CSV file
        string csvPath = "multi_symbology.csv";

        // Create a StreamWriter to generate the CSV and write the header line
        using (var writer = new StreamWriter(csvPath, false))
        {
            writer.WriteLine("CodeType,CodeText,ReadingQuality");

            // Initialize BarCodeReader with the desired symbologies (Code39, Code128, QR)
            using (var reader = new BarCodeReader(imagePath, DecodeType.Code39, DecodeType.Code128, DecodeType.QR))
            {
                // Iterate through all detected barcodes
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Escape fields that may contain commas, quotes, or newlines
                    string line = $"{EscapeCsv(result.CodeTypeName)},{EscapeCsv(result.CodeText)},{result.ReadingQuality}";
                    writer.WriteLine(line);
                }
            }
        }

        // Inform the user that processing is complete
        Console.WriteLine($"Results written to {csvPath}");
    }

    /// <summary>
    /// Escapes a string for safe inclusion in a CSV file.
    /// </summary>
    /// <param name="value">The raw string value.</param>
    /// <returns>The CSV‑escaped string.</returns>
    static string EscapeCsv(string value)
    {
        if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
        {
            value = value.Replace("\"", "\"\"");
            return $"\"{value}\"";
        }
        return value;
    }
}