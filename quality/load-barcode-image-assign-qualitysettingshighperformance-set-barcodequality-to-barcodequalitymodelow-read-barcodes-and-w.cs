// Title: Read Code128 barcode with low quality mode and export confidence levels to CSV
// Description: Demonstrates loading a barcode image, applying high‑performance settings with low barcode quality, reading the barcode, and writing the confidence values to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode reading and quality‑settings category. It shows how to configure QualitySettings, adjust BarcodeQualityMode, decode specific symbologies, and export results. Developers working with barcode recognition often need to balance performance and accuracy, and this snippet illustrates typical API usage for such scenarios.
// Prompt: Load a barcode image, assign QualitySettings.HighPerformance, set BarcodeQuality to BarcodeQualityMode.Low, read barcodes, and write confidence levels to a CSV file.
// Tags: code128, barcode reading, csv output, aspose.barcode, qualitysettings, low quality mode

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates barcode generation, reading with specific quality settings, and exporting results to CSV.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code128 barcode, reads it using low quality mode, and writes confidence data to a CSV file.
    /// </summary>
    static void Main()
    {
        // Create a temporary working directory for the demo files
        string workDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define file paths for the barcode image and the CSV report
        string barcodePath = Path.Combine(workDir, "sample.png");
        string csvPath = Path.Combine(workDir, "results.csv");

        // Generate a simple Code128 barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the image was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read the barcode using high‑performance preset and low barcode quality mode
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            // Apply performance‑oriented quality settings
            reader.QualitySettings = QualitySettings.HighPerformance;
            // Reduce barcode quality to speed up processing
            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low;

            // Perform the barcode recognition
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write recognition results, including confidence levels, to a CSV file
            using (var writer = new StreamWriter(csvPath, false, Encoding.UTF8))
            {
                writer.WriteLine("CodeTypeName,CodeText,Confidence");
                foreach (BarCodeResult result in results)
                {
                    // Confidence may be null; output an empty string in that case
                    string confidence = result.Confidence != null ? result.Confidence.ToString() : "";
                    writer.WriteLine($"{result.CodeTypeName},{result.CodeText},{confidence}");
                }
            }

            Console.WriteLine($"Read {results.Length} barcode(s). Results written to: {csvPath}");
        }
    }
}