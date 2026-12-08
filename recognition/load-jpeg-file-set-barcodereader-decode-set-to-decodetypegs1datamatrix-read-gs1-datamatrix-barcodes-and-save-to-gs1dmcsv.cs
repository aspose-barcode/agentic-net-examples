// Title: Read GS1 DataMatrix barcodes from JPEG and export to CSV
// Description: Loads a JPEG image, decodes any GS1 DataMatrix barcodes using Aspose.BarCode, and writes the results to a CSV file.
// Category-Description: This example demonstrates barcode recognition with Aspose.BarCode, focusing on the BarCodeReader class and DecodeType enumeration. It shows how to configure the reader for a specific symbology (GS1 DataMatrix), process an image file, and export decoded information to a common data format (CSV). Developers working on inventory, logistics, or any system that needs to extract GS1 DataMatrix data from images will find this pattern useful.
// Prompt: Load a JPEG file, set BarCodeReader decode set to DecodeType.GS1DataMatrix, read GS1 DataMatrix barcodes, and save to gs1dm.csv.
// Tags: gs1datamatrix, barcode, reading, csv, aspose.barcode, barcodereader, decode, image processing

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates loading a JPEG image, decoding GS1 DataMatrix barcodes,
/// and writing the results to a CSV file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Accepts optional command‑line arguments for input image and output CSV paths.
    /// </summary>
    /// <param name="args">args[0] = input image path (default: "input.jpg"); args[1] = output CSV path (default: "gs1dm.csv").</param>
    static void Main(string[] args)
    {
        // Determine input image path and output CSV path, using defaults if not provided.
        string imagePath = args.Length > 0 ? args[0] : "input.jpg";
        string csvPath = args.Length > 1 ? args[1] : "gs1dm.csv";

        // Verify that the specified image file exists before proceeding.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        try
        {
            // Initialize BarCodeReader to decode only GS1 DataMatrix barcodes from the image.
            using (var reader = new BarCodeReader(imagePath, DecodeType.GS1DataMatrix))
            {
                // Perform the barcode detection and retrieve all results.
                BarCodeResult[] results = reader.ReadBarCodes();

                // Open a StreamWriter to create (or overwrite) the CSV file.
                using (var writer = new StreamWriter(csvPath, false))
                {
                    // Write CSV header line.
                    writer.WriteLine("CodeText,CodeTypeName,ReadingQuality");

                    // Iterate over each decoded barcode and write a CSV record.
                    foreach (BarCodeResult result in results)
                    {
                        string line = $"{EscapeCsv(result.CodeText)},{EscapeCsv(result.CodeTypeName)},{result.ReadingQuality}";
                        writer.WriteLine(line);
                    }
                }

                // Inform the user about the number of decoded barcodes and the output location.
                Console.WriteLine($"Decoded {results.Length} barcode(s). Results saved to {csvPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.WriteLine($"Error processing barcode: {ex.Message}");
        }
    }

    /// <summary>
    /// Escapes a string for safe inclusion in a CSV file.
    /// </summary>
    /// <param name="field">The field value to escape.</param>
    /// <returns>An escaped CSV field.</returns>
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