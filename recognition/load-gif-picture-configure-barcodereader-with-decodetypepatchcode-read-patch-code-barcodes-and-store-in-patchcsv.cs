// Title: Read Patch Code barcodes from a GIF image and export to CSV
// Description: Demonstrates loading a GIF file, configuring BarCodeReader for PatchCode decoding, extracting barcode data, and saving the results to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the use of BarCodeReader with DecodeType.PatchCode. It illustrates typical scenarios such as batch processing of images, extracting Patch Code symbology, and exporting data for further analysis. Developers working with barcode scanning, image processing, or data export will find this pattern useful.
// Prompt: Load a GIF picture, configure BarCodeReader with DecodeType.PatchCode, read Patch code barcodes, and store in patch.csv.
// Tags: patchcode, barcode, csv, aspose.barcode, barcodereader, image-processing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading Patch Code barcodes from a GIF image and writing the results to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Loads the input image, reads barcodes, and writes them to a CSV file.
    /// </summary>
    static void Main()
    {
        // Define input GIF file and output CSV file paths
        string inputPath = "input.gif";
        string outputPath = "patch.csv";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize BarCodeReader to decode only Patch Code symbology
        using (var reader = new BarCodeReader(inputPath, DecodeType.PatchCode))
        {
            BarCodeResult[] results;

            // Attempt to read barcodes and handle any runtime errors
            try
            {
                results = reader.ReadBarCodes();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading barcodes: {ex.Message}");
                return;
            }

            // Write the barcode results to a CSV file
            using (var writer = new StreamWriter(outputPath, false))
            {
                // Write CSV header
                writer.WriteLine("CodeText,CodeTypeName,ReadingQuality");

                // Write each barcode result as a CSV line, escaping fields as needed
                foreach (BarCodeResult result in results)
                {
                    string line = $"{EscapeCsv(result.CodeText)},{EscapeCsv(result.CodeTypeName)},{result.ReadingQuality}";
                    writer.WriteLine(line);
                }
            }

            Console.WriteLine($"Read {results.Length} barcode(s). Results saved to {outputPath}");
        }
    }

    /// <summary>
    /// Escapes a string for safe inclusion in a CSV file.
    /// </summary>
    /// <param name="field">The field value to escape.</param>
    /// <returns>A CSV‑escaped string.</returns>
    static string EscapeCsv(string field)
    {
        if (field == null)
            return "";
        if (field.Contains("\"") || field.Contains(",") || field.Contains("\n") || field.Contains("\r"))
        {
            field = field.Replace("\"", "\"\"");
            return $"\"{field}\"";
        }
        return field;
    }
}