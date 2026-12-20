// Title: Read Postal Barcodes from BMP and Export to CSV
// Description: Demonstrates loading a BMP image, using BarCodeReader with DecodeType.PostalTypes to detect postal barcodes, and writing the extracted details to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on postal symbologies. It showcases the BarCodeReader class with DecodeType.PostalTypes, typical for applications that need to process mail sorting barcodes such as POSTNET, RM4SCC, and Intelligent Mail. Developers often use this pattern to batch‑process scanned images and generate reports for downstream logistics systems.
// Prompt: Load a BMP file, configure BarCodeReader with DecodeType.PostalTypes, detect postal barcodes, and export details to postal_report.csv.
// Tags: barcode, postal, read, csv, aspose.barcode, barcodereader, decodetype

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads postal barcodes from a BMP image and writes the results to a CSV report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Loads the image, scans for postal barcodes, and creates a CSV file with the detection details.
    /// </summary>
    static void Main()
    {
        // Paths for the input image and output CSV report
        string imagePath = "postal.bmp";
        string csvPath = "postal_report.csv";

        // Verify that the BMP file exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize BarCodeReader to detect only postal barcode types
        using (var reader = new BarCodeReader(imagePath, DecodeType.PostalTypes))
        {
            // Perform the barcode detection
            BarCodeResult[] results = reader.ReadBarCodes();

            // Create (or overwrite) the CSV file and write the header line
            using (var writer = new StreamWriter(csvPath, false, Encoding.UTF8))
            {
                writer.WriteLine("CodeType,CodeText,ReadingQuality,X,Y,Width,Height,Angle");

                // Write a line for each detected barcode
                foreach (BarCodeResult result in results)
                {
                    var rect = result.Region.Rectangle;
                    string line = $"{EscapeCsv(result.CodeTypeName)},{EscapeCsv(result.CodeText)},{result.ReadingQuality},{rect.X},{rect.Y},{rect.Width},{rect.Height},{result.Region.Angle}";
                    writer.WriteLine(line);
                }
            }
        }

        Console.WriteLine($"Report written to {csvPath}");
    }

    /// <summary>
    /// Escapes a string for safe inclusion in a CSV file.
    /// </summary>
    /// <param name="value">The string value to escape.</param>
    /// <returns>The escaped CSV string.</returns>
    static string EscapeCsv(string value)
    {
        if (value == null)
            return string.Empty;

        // Enclose the value in quotes if it contains a quote or a comma
        if (value.Contains("\"") || value.Contains(","))
        {
            string escaped = value.Replace("\"", "\"\"");
            return $"\"{escaped}\"";
        }

        return value;
    }
}