// Title: Performance Benchmark of Barcode Recognition Across XDimension Settings
// Description: Demonstrates generating sample Code128 barcodes and measuring recognition time using different XDimension quality settings, outputting the results in CSV format.
// Category-Description: This example belongs to the Aspose.BarCode performance testing category, showcasing the use of BarcodeGenerator for image creation and BarCodeReader with QualitySettings for recognition. Developers often need to evaluate how XDimension variations affect decoding speed, especially when optimizing scanning applications. The key API classes include BarcodeGenerator, BarCodeReader, XDimensionMode, and QualitySettings, which are commonly used for generating barcodes, configuring recognition parameters, and gathering performance metrics.
// Prompt: Generate performance graphs comparing recognition time versus XDimension values for a sample dataset.
// Tags: barcode symbology, performance, recognition, xdimension, aspose.barcode, code128, csv output

using System;
using System.IO;
using System.Diagnostics;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Provides a sample that benchmarks barcode recognition time across different XDimension settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates sample barcodes, runs recognition benchmarks,
    /// outputs CSV data, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for generated barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "Perf_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate a set of sample barcode images (Code128)
        int sampleCount = 5;
        var barcodeFiles = new string[sampleCount];
        for (int i = 0; i < sampleCount; i++)
        {
            string codeText = $"Sample{i + 1:D2}";
            string filePath = Path.Combine(tempFolder, $"barcode_{i + 1}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            barcodeFiles[i] = filePath;
        }

        // Define the XDimension quality modes to be evaluated
        var modes = new[]
        {
            XDimensionMode.Normal,
            XDimensionMode.Small,
            XDimensionMode.UseMinimalXDimension
        };

        // Output CSV header for later analysis
        Console.WriteLine("Mode,MinimalXDimension,TimeMs,BarcodesRead");

        // Perform recognition benchmark for each XDimension mode
        foreach (var mode in modes)
        {
            Stopwatch sw = new Stopwatch();
            int totalRead = 0;
            sw.Start();

            // Recognize each generated barcode using the current mode
            foreach (var file in barcodeFiles)
            {
                BaseDecodeType decodeType = DecodeType.Code128;
                using (var reader = new BarCodeReader(file, decodeType))
                {
                    // Apply the XDimension setting
                    reader.QualitySettings.XDimension = mode;

                    // If using minimal XDimension, set an explicit value
                    if (mode == XDimensionMode.UseMinimalXDimension)
                    {
                        reader.QualitySettings.MinimalXDimension = 1;
                    }

                    // Read barcodes and accumulate count
                    var results = reader.ReadBarCodes();
                    totalRead += results.Length;
                }
            }

            sw.Stop();
            double elapsedMs = sw.Elapsed.TotalMilliseconds;
            string modeName = mode.ToString();
            string minimalX = mode == XDimensionMode.UseMinimalXDimension ? "1" : "";
            Console.WriteLine($"{modeName},{minimalX},{elapsedMs:F2},{totalRead}");
        }

        // Clean up temporary files and folder
        try
        {
            foreach (var file in barcodeFiles)
            {
                if (File.Exists(file))
                {
                    File.Delete(file);
                }
            }
            if (Directory.Exists(tempFolder))
            {
                Directory.Delete(tempFolder, true);
            }
        }
        catch
        {
            // Ignore any cleanup errors
        }
    }
}