// Title: Read Code128 barcode with high quality settings and export results to CSV
// Description: This example generates a Code128 barcode image, applies Aspose.BarCode high‑quality recognition settings with minimal X‑dimension, reads the barcode, and writes the confidence and reading quality values to a CSV file.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition workflow focusing on QualitySettings. It shows how to configure high‑quality mode, adjust XDimension using XDimensionMode.UseMinimalXDimension, and extract detailed read metrics such as confidence and reading quality. Ideal for developers needing precise barcode scanning and reporting in .NET applications.
// Prompt: Load a supported 1D or postal barcode image, apply QualitySettings.HighQuality, set XDimension to XDimensionMode.UseMinimalXDimension and MinimalXDimension to 1, read barcodes, and generate CSV containing confidence and reading quality.
// Tags: code128, barcode, generation, recognition, highquality, xdimension, csv, confidence, readingquality, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates barcode generation, high‑quality recognition, and CSV export of read metrics using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point: creates a barcode image, reads it with specific quality settings, and writes results to a CSV file.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the generated image and the CSV output
        string imagePath = Path.Combine(tempFolder, "sample.png");
        string csvPath = Path.Combine(tempFolder, "results.csv");

        // Generate a sample Code128 barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Barcode image not found: " + imagePath);
            return;
        }

        // Initialize the barcode reader for the generated image, targeting Code128 symbology
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            // Apply the HighQuality preset to improve recognition accuracy
            reader.QualitySettings = QualitySettings.HighQuality;

            // Configure XDimension to use the minimal possible value (1 pixel)
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            reader.QualitySettings.MinimalXDimension = 1f;

            // Perform barcode recognition
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write recognition results (code text, confidence, reading quality) to a CSV file
            using (var writer = new StreamWriter(csvPath))
            {
                writer.WriteLine("CodeText,Confidence,ReadingQuality");
                foreach (var result in results)
                {
                    string confidence = result.Confidence.ToString();
                    string line = $"{result.CodeText},{confidence},{result.ReadingQuality}";
                    writer.WriteLine(line);
                }
            }

            Console.WriteLine($"Processed {results.Length} barcode(s). CSV saved to: {csvPath}");
        }

        // Optional cleanup: remove the temporary folder and its contents
        // Directory.Delete(tempFolder, true);
    }
}