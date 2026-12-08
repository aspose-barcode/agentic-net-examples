// Title: Read multiple barcode types from a JPEG image and export results to CSV
// Description: Demonstrates how to use Aspose.BarCode's BarCodeReader to detect Code128, PDF417, and QR codes in a JPEG file and write the findings to a CSV file.
// Category-Description: This example belongs to the barcode recognition category of Aspose.BarCode. It showcases the BarCodeReader class with multi‑symbology decoding (DecodeType) to process image files, a common task for developers who need to extract barcode data from scanned documents or photos. Typical use cases include inventory scanning, document processing, and data migration where results are exported for further analysis.
// Prompt: Create BarCodeReader with JPEG file, assign MultiDecodeType Code128, PDF417, QR, read barcodes, export CSV.
// Tags: barcode, barcode recognition, code128, pdf417, qr, csv export, aspose.barcode, multidecode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading multiple barcode symbologies from an image and exporting the results to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Loads a JPEG image, reads Code128, PDF417, and QR barcodes, and writes the results to a CSV file.
    /// </summary>
    static void Main()
    {
        // Build the full path to the source JPEG image.
        string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.jpg");

        // Verify that the image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Define the output CSV file path.
        string csvPath = Path.Combine(Directory.GetCurrentDirectory(), "barcodes.csv");

        try
        {
            // Initialize BarCodeReader with the image and the desired decode types (Code128, PDF417, QR).
            using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Code128, DecodeType.Pdf417, DecodeType.QR))
            {
                // Read all barcodes that match the specified types.
                BarCodeResult[] results = reader.ReadBarCodes();

                // Write the results to a CSV file.
                using (StreamWriter writer = new StreamWriter(csvPath, false))
                {
                    // Write CSV header.
                    writer.WriteLine("CodeType,CodeText,ReadingQuality");

                    // Write each barcode result as a CSV line, escaping fields as needed.
                    foreach (BarCodeResult result in results)
                    {
                        string line = $"{EscapeCsv(result.CodeTypeName)},{EscapeCsv(result.CodeText)},{result.ReadingQuality}";
                        writer.WriteLine(line);
                    }
                }

                // Inform the user about the operation outcome.
                Console.WriteLine($"Read {results.Length} barcode(s). CSV saved to {csvPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    /// <summary>
    /// Escapes a string for safe inclusion in a CSV file.
    /// </summary>
    /// <param name="s">The input string to escape.</param>
    /// <returns>The escaped CSV string.</returns>
    static string EscapeCsv(string s)
    {
        // If the string contains commas, quotes, or newlines, wrap it in quotes and escape internal quotes.
        if (s.Contains(",") || s.Contains("\"") || s.Contains("\n"))
        {
            s = s.Replace("\"", "\"\"");
            return $"\"{s}\"";
        }
        return s;
    }
}