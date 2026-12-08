// Title: Read Code128 barcode from JPEG and export results to CSV using Aspose.BarCode
// Description: This example generates a Code128 barcode image in JPEG format, reads it with BarCodeReader, and writes the decoded information to a CSV file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition workflow: generating a barcode image, configuring BarCodeReader with a specific DecodeType, extracting barcode data, and exporting to CSV. Covers key classes like BarcodeGenerator, BarCodeReader, BarCodeResult, and common tasks such as image handling and result serialization. Useful for developers needing to integrate barcode scanning and reporting in .NET applications.
// Prompt: Use BarCodeReader with JPEG file, set DecodeType to Code128, read barcodes, export CSV file.
// Tags: code128, barcode, reading, csv, aspose.barcode, barcodereader, barcodegenerator

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a Code128 barcode, reading it from a JPEG file,
/// and exporting the decoded results to a CSV file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, recognition, and CSV export.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a temporary working folder and define file paths for the image and CSV.
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "code128.jpg");
        string csvPath = Path.Combine(tempFolder, "result.csv");

        // --------------------------------------------------------------------
        // Generate a Code128 barcode image and save it as JPEG.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Jpeg);
        }

        // --------------------------------------------------------------------
        // Verify that the barcode image was created successfully.
        // --------------------------------------------------------------------
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // --------------------------------------------------------------------
        // Set up the reader to decode only Code128 barcodes from the JPEG file.
        // --------------------------------------------------------------------
        BaseDecodeType decodeType = DecodeType.Code128;
        List<string> csvLines = new List<string>();
        csvLines.Add("CodeTypeName,CodeText,ReadingQuality"); // CSV header

        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            // Read all barcodes found in the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            foreach (BarCodeResult result in results)
            {
                // Build a CSV line with proper escaping.
                string line = $"{EscapeCsv(result.CodeTypeName)},{EscapeCsv(result.CodeText)},{result.ReadingQuality}";
                csvLines.Add(line);

                // Output the result to the console for immediate feedback.
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText} (Quality: {result.ReadingQuality})");
            }
        }

        // --------------------------------------------------------------------
        // Write the collected CSV lines to the output file.
        // --------------------------------------------------------------------
        try
        {
            File.WriteAllLines(csvPath, csvLines);
            Console.WriteLine($"CSV file written to: {csvPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error writing CSV: {ex.Message}");
        }
    }

    // ------------------------------------------------------------------------
    // Helper method: Simple CSV escaping for commas, quotes, and newlines.
    // ------------------------------------------------------------------------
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