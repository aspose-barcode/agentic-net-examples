// Title: Read barcode with high‑performance settings and export metrics to JSON
// Description: Demonstrates loading a barcode image, configuring high‑performance quality settings (including deconvolution and inverse image), reading all supported symbologies, and saving the extracted metrics to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition and analysis category. It showcases how to use BarCodeReader with QualitySettings to optimize performance, apply deconvolution and inverse image processing, and collect detailed reading metrics. Developers often need such patterns when processing large batches of images or when fine‑tuning recognition parameters for challenging scans.
// Prompt: Load a barcode image, assign QualitySettings.HighPerformance, set Deconvolution to DeconvolutionMode.Normal and set InverseImage to InverseImageMode.Enabled, read barcodes, and save combined metrics to JSON.
// Tags: code128, barcode reading, json output, qualitysettings, deconvolution, inverseimage, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates barcode generation, high‑performance recognition, and metric export to JSON using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the sample. Generates a barcode, reads it with optimized settings, and writes metrics to a JSON file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample files.
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the generated image and the output JSON.
        string imagePath = Path.Combine(tempFolder, "sample.png");
        string jsonPath = Path.Combine(tempFolder, "metrics.json");

        // Generate a sample Code128 barcode image.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Prepare a list to hold the reading metrics for each detected barcode.
        var metrics = new List<BarcodeMetric>();

        // Initialize the barcode reader with all supported decode types.
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Apply high‑performance quality settings.
            reader.QualitySettings = QualitySettings.HighPerformance;
            reader.QualitySettings.Deconvolution = DeconvolutionMode.Normal;
            reader.QualitySettings.InverseImage = InverseImageMode.Enabled;

            // Read all barcodes from the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Collect metrics for each detected barcode.
            foreach (var result in results)
            {
                var rect = result.Region.Rectangle;
                metrics.Add(new BarcodeMetric
                {
                    CodeText = result.CodeText,
                    CodeTypeName = result.CodeTypeName,
                    ReadingQuality = result.ReadingQuality,
                    RegionX = rect.X,
                    RegionY = rect.Y,
                    RegionWidth = rect.Width,
                    RegionHeight = rect.Height,
                    RegionAngle = result.Region.Angle
                });
            }
        }

        // Serialize the metrics list to a formatted JSON string.
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(metrics, jsonOptions);
        File.WriteAllText(jsonPath, json);

        // Inform the user where the JSON file was saved.
        Console.WriteLine($"Metrics saved to: {jsonPath}");
    }

    /// <summary>
    /// Simple DTO for holding barcode reading metrics.
    /// </summary>
    private class BarcodeMetric
    {
        public string CodeText { get; set; }
        public string CodeTypeName { get; set; }
        public double ReadingQuality { get; set; }
        public double RegionX { get; set; }
        public double RegionY { get; set; }
        public double RegionWidth { get; set; }
        public double RegionHeight { get; set; }
        public double RegionAngle { get; set; }
    }
}