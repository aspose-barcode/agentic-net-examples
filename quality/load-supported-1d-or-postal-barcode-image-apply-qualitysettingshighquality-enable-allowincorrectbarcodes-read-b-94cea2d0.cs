// Title: Read barcode from image with high quality settings and export results to CSV
// Description: Demonstrates loading a 1D barcode image, configuring high‑quality recognition, allowing incorrect barcodes, and writing decoded data with quality scores to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the use of BarCodeReader, QualitySettings, and CSV export. Developers often need to read barcodes from images with precise quality metrics, handle imperfect scans, and store results for further processing. The snippet illustrates typical steps for image‑based barcode decoding in .NET applications.
// Prompt: Load a supported 1D or postal barcode image, apply QualitySettings.HighQuality, enable AllowIncorrectBarcodes, read barcodes, and write decoded data with quality scores to CSV.
// Tags: barcode, code128, barcode recognition, csv export, qualitysettings, allowincorrectbarcodes, aspose.barcode, .net

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a barcode, reads it with high‑quality settings,
/// allows incorrect barcodes, and writes the decoded information together with
/// reading quality scores to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, recognition,
    /// and CSV export.
    /// </summary>
    static void Main()
    {
        // -----------------------------------------------------------------
        // Prepare a temporary folder for generated files
        // -----------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // -----------------------------------------------------------------
        // Generate a sample Code128 barcode image
        // -----------------------------------------------------------------
        string barcodePath = Path.Combine(tempFolder, "sample.png");
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // -----------------------------------------------------------------
        // Verify that the barcode image was created successfully
        // -----------------------------------------------------------------
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // -----------------------------------------------------------------
        // Define the CSV output file path
        // -----------------------------------------------------------------
        string csvPath = Path.Combine(tempFolder, "results.csv");

        // -----------------------------------------------------------------
        // Read the barcode using high‑quality settings and allow incorrect barcodes
        // -----------------------------------------------------------------
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
        {
            // Apply high‑quality recognition
            reader.QualitySettings = QualitySettings.HighQuality;
            // Permit decoding of barcodes that may be partially damaged or malformed
            reader.QualitySettings.AllowIncorrectBarcodes = true;

            // Perform the recognition
            BarCodeResult[] results = reader.ReadBarCodes();

            // -----------------------------------------------------------------
            // Write the recognition results to a CSV file
            // -----------------------------------------------------------------
            using (var writer = new StreamWriter(csvPath, false, System.Text.Encoding.UTF8))
            {
                writer.WriteLine("CodeType,CodeText,ReadingQuality");
                foreach (BarCodeResult result in results)
                {
                    string line = $"{EscapeCsv(result.CodeTypeName)},{EscapeCsv(result.CodeText)},{result.ReadingQuality}";
                    writer.WriteLine(line);
                }
            }
        }

        // -----------------------------------------------------------------
        // Output the locations of the generated files
        // -----------------------------------------------------------------
        Console.WriteLine($"Barcode image: {barcodePath}");
        Console.WriteLine($"CSV results: {csvPath}");
    }

    /// <summary>
    /// Escapes a string for safe inclusion in a CSV file.
    /// </summary>
    /// <param name="value">The string to escape.</param>
    /// <returns>The escaped CSV field.</returns>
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