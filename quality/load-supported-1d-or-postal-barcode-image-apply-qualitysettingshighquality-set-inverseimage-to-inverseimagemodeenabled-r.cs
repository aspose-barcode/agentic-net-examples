// Title: Read 1D or Postal Barcode with High Quality Settings and Export to CSV
// Description: Demonstrates loading a barcode image, enabling high‑quality and inverse‑image processing, reading the barcode, and saving the type, confidence and reading quality to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to configure QualitySettings (including InverseImageMode) with the BarCodeReader class to improve detection accuracy. Typical scenarios include scanning 1D and postal symbologies in low‑contrast or inverted images and exporting results for reporting or further analysis. Developers often need to adjust quality parameters, read multiple barcodes, and serialize the output to common formats such as CSV.
// Prompt: Load a supported 1D or postal barcode image, apply QualitySettings.HighQuality, set InverseImage to InverseImageMode.Enabled, read barcodes, and export CSV containing barcode type, confidence, and quality.
// Tags: barcode, 1d, postal, reading, highquality, inverseimage, csv, export, aspose.barcode, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates barcode reading with high‑quality settings and CSV export.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads an image, configures the reader, extracts barcode data, and writes results to a CSV file.
    /// </summary>
    /// <param name="args">Command‑line arguments; the first argument can specify the image path.</param>
    static void Main(string[] args)
    {
        // Determine input image path: use first argument if provided, otherwise default to "barcode.png".
        string imagePath = args.Length > 0 ? args[0] : "barcode.png";

        // Verify that the image file exists before proceeding.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return;
        }

        // Define the output CSV file path.
        string csvPath = "barcode_results.csv";

        // Initialize the barcode reader for Code128 (or any supported 1D/postal symbology).
        // HighQuality settings improve detection; InverseImage handles inverted images.
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            reader.QualitySettings = QualitySettings.HighQuality;
            reader.QualitySettings.InverseImage = InverseImageMode.Enabled;

            // Perform the recognition and obtain all detected results.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write the results to a CSV file with a header row.
            using (StreamWriter writer = new StreamWriter(csvPath, false))
            {
                writer.WriteLine("BarcodeType,Confidence,ReadingQuality");
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName},{result.Confidence},{result.ReadingQuality}");
                }
            }
        }

        Console.WriteLine($"Barcode reading completed. Results saved to '{csvPath}'.");
    }
}