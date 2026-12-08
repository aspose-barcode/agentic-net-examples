// Title: Read barcode with high-performance settings and export confidence to CSV
// Description: Demonstrates loading a barcode image, configuring high‑performance recognition with minimal X‑dimension, reading the barcode, and writing the reading confidence to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, showcasing how to use BarCodeReader together with QualitySettings to optimize performance and control X‑dimension handling. Typical use cases include batch processing of barcode images where speed and accurate confidence metrics are required. Developers often need to adjust QualitySettings, select specific DecodeTypes, and export results for reporting or further analysis.
// Prompt: Load a barcode image, set QualitySettings.HighPerformance, set XDimension to XDimensionMode.UseMinimalXDimension, set MinimalXDimension to 2, read barcodes, and write confidence to CSV.
// Tags: barcode symbology, recognition, csv output, qualitysettings, xdimension, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a barcode image using high‑performance settings,
/// forces minimal X‑dimension, and writes the reading quality to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for all generated files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the path for the barcode image that will be generated
        string barcodePath = Path.Combine(tempFolder, "sample.png");

        // Generate a simple Code128 barcode and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Initialize the reader with the generated image and specify the expected symbology
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            // Apply high‑performance quality settings
            reader.QualitySettings = QualitySettings.HighPerformance;

            // Configure X‑dimension handling to use the minimal possible value
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            reader.QualitySettings.MinimalXDimension = 2f;

            // Perform the barcode recognition
            BarCodeResult[] results = reader.ReadBarCodes();

            // Prepare CSV output path
            string csvPath = Path.Combine(tempFolder, "result.csv");

            // Write the recognition results (code text and reading quality) to CSV
            using (var writer = new StreamWriter(csvPath))
            {
                writer.WriteLine("CodeText,ReadingQuality");
                foreach (var result in results)
                {
                    // Escape double quotes in the code text for CSV compliance
                    string codeText = result.CodeText?.Replace("\"", "\"\"");
                    writer.WriteLine($"\"{codeText}\",{result.ReadingQuality}");
                }
            }

            Console.WriteLine($"Read {results.Length} barcode(s). CSV written to: {csvPath}");
        }
    }
}