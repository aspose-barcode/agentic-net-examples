// Title: Barcode recognition performance measurement across quality presets
// Description: Demonstrates generating sample barcodes, then measuring and logging the time required to recognize each image while applying different QualitySettings presets. Useful for evaluating the performance impact of quality configurations.
// Category-Description: This example belongs to the Aspose.BarCode performance tuning category, illustrating how to use BarCodeGenerator for creating barcodes and BarCodeReader with QualitySettings to benchmark recognition speed. Developers often need to compare NormalQuality, HighPerformance, HighQuality, and MaxQuality presets to choose the optimal trade‑off between speed and accuracy in batch processing scenarios. The snippet showcases key API classes such as BarcodeGenerator, BarCodeReader, QualitySettings, and DecodeType.
// Prompt: Log recognition duration for each image when varying QualitySettings presets to evaluate performance impact.
// Tags: barcode, performance, qualitysettings, recognition, benchmarking, generation, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates barcode generation and recognition timing across different QualitySettings presets.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample barcodes, measures recognition time for each quality preset, logs results, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for sample barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodePerf_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // List to hold generated image file paths
        List<string> imageFiles = new List<string>();

        // Generate sample barcodes of different symbologies
        GenerateBarcode(EncodeTypes.Code128, "1234567890", Path.Combine(tempFolder, "code128.png"), imageFiles);
        GenerateBarcode(EncodeTypes.QR, "https://example.com", Path.Combine(tempFolder, "qr.png"), imageFiles);
        GenerateBarcode(EncodeTypes.DataMatrix, "SampleDataMatrix", Path.Combine(tempFolder, "datamatrix.png"), imageFiles);

        // Define quality presets to test
        var presets = new (string Name, QualitySettings Settings)[]
        {
            ("NormalQuality", QualitySettings.NormalQuality),
            ("HighPerformance", QualitySettings.HighPerformance),
            ("HighQuality", QualitySettings.HighQuality),
            ("MaxQuality", QualitySettings.MaxQuality)
        };

        // Log CSV header
        Console.WriteLine("Image,Preset,RecognitionTimeMs");

        // Perform recognition for each preset and each image
        foreach (var preset in presets)
        {
            foreach (string imagePath in imageFiles)
            {
                // Verify the image file exists before attempting recognition
                if (!File.Exists(imagePath))
                {
                    Console.WriteLine($"{Path.GetFileName(imagePath)},{preset.Name},FileNotFound");
                    continue;
                }

                try
                {
                    // Initialize the reader for all supported barcode types
                    using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
                    {
                        // Apply the current quality preset
                        reader.QualitySettings = preset.Settings;

                        // Measure recognition time
                        Stopwatch sw = Stopwatch.StartNew();
                        BarCodeResult[] results = reader.ReadBarCodes();
                        sw.Stop();

                        // Output CSV line with elapsed milliseconds
                        Console.WriteLine($"{Path.GetFileName(imagePath)},{preset.Name},{sw.ElapsedMilliseconds}");
                    }
                }
                catch (Exception ex)
                {
                    // Log any errors that occur during recognition
                    Console.WriteLine($"{Path.GetFileName(imagePath)},{preset.Name},Error:{ex.Message}");
                }
            }
        }

        // Cleanup generated files and temporary folder (optional)
        try
        {
            foreach (string file in imageFiles)
            {
                if (File.Exists(file))
                {
                    File.Delete(file);
                }
            }
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }

    /// <summary>
    /// Generates a barcode image using the specified encode type and text, saves it to the given path, and records the path.
    /// </summary>
    /// <param name="encodeType">The barcode symbology to encode.</param>
    /// <param name="codeText">The data to encode in the barcode.</param>
    /// <param name="outputPath">File path where the barcode image will be saved.</param>
    /// <param name="collection">List that collects generated image file paths.</param>
    static void GenerateBarcode(BaseEncodeType encodeType, string codeText, string outputPath, List<string> collection)
    {
        using (var generator = new BarcodeGenerator(encodeType, codeText))
        {
            // Save the barcode using default settings (auto size) in PNG format
            generator.Save(outputPath, BarCodeImageFormat.Png);
            collection.Add(outputPath);
        }
    }
}