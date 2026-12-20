// Title: Read barcode with maximum quality and inverse image, export confidence and quality to CSV
// Description: Demonstrates loading a 1D barcode image, applying Aspose.BarCode's MaxQuality settings with inverse image enabled, reading the barcode, and saving the confidence and reading quality metrics to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to configure QualitySettings (including MaxQuality and InverseImageMode) for optimal reading results. It illustrates typical use cases such as high‑precision barcode scanning, handling inverted images, and exporting recognition metrics for analysis. Developers working with barcode scanning, quality tuning, or data reporting will find these patterns useful.
// Prompt: Load a supported 1D or postal barcode image, use QualitySettings.MaxQuality, set InverseImage to InverseImageMode.Enabled, read barcodes, and store confidence and quality in CSV.
// Tags: barcode, recognition, csv, qualitysettings, inverseimage, code128, aspose.barcode

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates barcode generation, high‑quality recognition with inverse image handling, and exporting results to CSV.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code128 barcode, reads it using MaxQuality settings, and writes results to a CSV file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for generated files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the barcode image and the CSV report
        string barcodePath = Path.Combine(tempFolder, "sample.png");
        string csvPath = Path.Combine(tempFolder, "results.csv");

        // Generate a sample Code128 barcode image
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify the image exists before attempting to read
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine($"Barcode image not found: {barcodePath}");
            return;
        }

        // Read the barcode with high quality settings and inverse image enabled
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            // Apply the MaxQuality preset
            reader.QualitySettings = QualitySettings.MaxQuality;
            // Enable inverse image processing
            reader.QualitySettings.InverseImage = InverseImageMode.Enabled;

            // Perform recognition
            BarCodeResult[] results = reader.ReadBarCodes();

            // Prepare CSV content with header row
            var sb = new StringBuilder();
            sb.AppendLine("CodeText,CodeTypeName,Confidence,ReadingQuality");

            // Append each recognition result as a CSV line
            foreach (BarCodeResult result in results)
            {
                string line = string.Format("{0},{1},{2},{3}",
                    EscapeCsv(result.CodeText),
                    EscapeCsv(result.CodeTypeName),
                    result.Confidence,
                    result.ReadingQuality);
                sb.AppendLine(line);
            }

            // Write CSV file using UTF‑8 encoding
            File.WriteAllText(csvPath, sb.ToString(), Encoding.UTF8);
            Console.WriteLine($"Recognition results written to: {csvPath}");
        }

        // Cleanup: optional removal of temporary files (comment out if inspection needed)
        // Directory.Delete(tempFolder, true);
    }

    // Simple CSV escaping for fields containing commas, quotes, or newlines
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