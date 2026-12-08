// Title: Read QR Code from PNG and Export Results to CSV
// Description: Demonstrates how to use Aspose.BarCode.BarCodeReader to decode QR codes from a PNG image and write the detection results to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, showcasing the BarCodeReader class with DecodeType settings. It illustrates typical use cases such as loading an image, performing barcode detection, iterating over FoundBarCodes, and exporting details (type, text, confidence, quality) to a CSV format. Developers working with barcode scanning, data extraction, and reporting often need similar patterns for batch processing and result persistence.
// Prompt: Create BarCodeReader with PNG file, set DecodeType to QR, invoke ReadBarCodes, iterate FoundBarCodes, save CSV.
// Tags: qr, barcode, recognition, csv, aspose.barcode, barcodereader, decode, export

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads QR codes from a PNG image using Aspose.BarCode
/// and writes the detection results to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Path to the input PNG image containing the QR code(s)
        string imagePath = "barcode.png";

        // Verify that the image file exists before attempting recognition
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return;
        }

        // Path for the output CSV file that will hold the recognition results
        string csvPath = "barcode_results.csv";

        // Initialize BarCodeReader for the specified image and restrict decoding to QR codes
        using (var reader = new BarCodeReader(imagePath, DecodeType.QR))
        {
            // Perform the barcode detection operation
            reader.ReadBarCodes();

            // Open a StreamWriter to create the CSV file and write the header row
            using (var writer = new StreamWriter(csvPath, false))
            {
                writer.WriteLine("CodeType,CodeText,Confidence,ReadingQuality");

                // Iterate over each detected barcode and write its details to the CSV
                foreach (var result in reader.FoundBarCodes)
                {
                    string codeType = EscapeCsv(result.CodeTypeName);
                    string codeText = EscapeCsv(result.CodeText);
                    string confidence = result.Confidence.ToString();
                    string readingQuality = result.ReadingQuality.ToString();

                    writer.WriteLine($"{codeType},{codeText},{confidence},{readingQuality}");
                }
            }
        }

        // Inform the user that the results have been saved
        Console.WriteLine($"Recognition results saved to: {csvPath}");
    }

    /// <summary>
    /// Escapes a string value for safe inclusion in a CSV file.
    /// </summary>
    /// <param name="value">The string to escape.</param>
    /// <returns>The escaped CSV string.</returns>
    static string EscapeCsv(string value)
    {
        if (value == null)
            return string.Empty;

        bool mustQuote = value.Contains("\"") || value.Contains(",") || value.Contains("\n") || value.Contains("\r");
        if (mustQuote)
        {
            string escaped = value.Replace("\"", "\"\"");
            return $"\"{escaped}\"";
        }
        return value;
    }
}