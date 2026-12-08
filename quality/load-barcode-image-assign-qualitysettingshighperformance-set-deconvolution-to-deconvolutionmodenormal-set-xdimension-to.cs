// Title: Barcode generation, high‑performance recognition, and JSON confidence export
// Description: Demonstrates creating a Code128 barcode image, configuring high‑performance quality settings for recognition, and exporting the reading quality of detected barcodes to a formatted JSON file.
// Category-Description: This example belongs to the Aspose.BarCode image processing and recognition category, showcasing the use of BarcodeGenerator, BarCodeReader, and QualitySettings classes. Typical use cases include batch barcode scanning with performance tuning and exporting results for downstream analysis. Developers often need to adjust deconvolution, X‑dimension, and other quality parameters to improve detection accuracy in varied imaging conditions.
// Prompt: Load a barcode image, assign QualitySettings.HighPerformance, set Deconvolution to DeconvolutionMode.Normal, set XDimension to XDimensionMode.UseMinimalXDimension and MinimalXDimension to 1, read barcodes, and save confidence enumeration to JSON.
// Tags: code128, barcode generation, barcode recognition, json output, qualitysettings, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates barcode generation, high‑performance recognition, and exporting results to JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a barcode, reads it with tuned quality settings, and writes recognition confidence to a JSON file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the generated image and the JSON output
        string imagePath = Path.Combine(tempFolder, "sample.png");
        string jsonPath = Path.Combine(tempFolder, "result.json");

        // -----------------------------------------------------------------
        // Generate a sample Code128 barcode image
        // -----------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // -----------------------------------------------------------------
        // Read the barcode using high‑performance quality settings
        // -----------------------------------------------------------------
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            // Apply the HighPerformance preset
            reader.QualitySettings = QualitySettings.HighPerformance;

            // Configure deconvolution to Normal mode
            reader.QualitySettings.Deconvolution = DeconvolutionMode.Normal;

            // Use minimal X‑dimension mode and set the minimal dimension to 1
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            reader.QualitySettings.MinimalXDimension = 1f;

            // Perform the barcode recognition
            BarCodeResult[] results = reader.ReadBarCodes();

            // -----------------------------------------------------------------
            // Prepare recognition results for JSON serialization
            // -----------------------------------------------------------------
            var jsonData = new List<object>();
            foreach (BarCodeResult result in results)
            {
                jsonData.Add(new
                {
                    result.CodeText,
                    result.CodeTypeName,
                    ReadingQuality = result.ReadingQuality
                });
            }

            // Serialize the results to a formatted JSON string
            string json = JsonSerializer.Serialize(jsonData, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonPath, json);
        }

        // Output the locations of the generated files
        Console.WriteLine($"Barcode image saved to: {imagePath}");
        Console.WriteLine($"Recognition results saved to: {jsonPath}");
    }
}