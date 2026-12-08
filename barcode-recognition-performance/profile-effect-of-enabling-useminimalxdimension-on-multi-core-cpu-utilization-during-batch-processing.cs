// Title: Batch barcode reading performance with XDimension modes
// Description: Demonstrates reading a batch of Code128 barcodes using normal XDimension and UseMinimalXDimension, measuring execution time for each scenario.
// Category-Description: This example belongs to the Aspose.BarCode reading and performance tuning category. It showcases the use of BarCodeReader, ProcessorSettings, and QualitySettings to control multithreaded execution and XDimension handling. Typical use cases include high‑throughput barcode scanning, batch image processing, and profiling the impact of different quality settings on CPU utilization. Developers often need to benchmark and optimize barcode recognition pipelines for multi‑core environments.
// Prompt: Profile the effect of enabling UseMinimalXDimension on multi‑core CPU utilization during batch processing.
// Tags: barcode, code128, reading, performance, multithreading, xdimension, aspose.barcode, qualitysettings

using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates batch processing of barcode images with different XDimension settings
/// and measures performance using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Generates sample barcode images, configures multithreaded processing,
    /// reads the barcodes using normal and minimal XDimension modes,
    /// and outputs timing results.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for generated barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate sample barcode images and collect their file paths
        List<string> barcodeFiles = new List<string>();
        for (int i = 1; i <= 5; i++)
        {
            string codeText = $"Sample{i:D3}";
            string filePath = Path.Combine(tempFolder, $"barcode_{i}.png");
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            barcodeFiles.Add(filePath);
        }

        // Configure multithreaded processor settings to utilize all available cores
        BarCodeReader.ProcessorSettings.UseAllCores = true;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = Environment.ProcessorCount;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = Environment.ProcessorCount * 2;

        // ------------------------------------------------------------
        // Scenario 1: Default XDimension (Normal)
        // ------------------------------------------------------------
        Stopwatch swNormal = Stopwatch.StartNew();
        int totalFoundNormal = 0;
        foreach (string file in barcodeFiles)
        {
            try
            {
                using (BarCodeReader reader = new BarCodeReader(file, DecodeType.Code128))
                {
                    // Set XDimension mode to Normal for explicitness
                    reader.QualitySettings.XDimension = XDimensionMode.Normal;
                    BarCodeResult[] results = reader.ReadBarCodes();
                    totalFoundNormal += results.Length;
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Failed to read {file}: {ex.Message}");
            }
        }
        swNormal.Stop();
        Console.WriteLine($"Normal XDimension - Barcodes read: {totalFoundNormal}, Time: {swNormal.ElapsedMilliseconds} ms");

        // ------------------------------------------------------------
        // Scenario 2: UseMinimalXDimension
        // ------------------------------------------------------------
        Stopwatch swMinimal = Stopwatch.StartNew();
        int totalFoundMinimal = 0;
        foreach (string file in barcodeFiles)
        {
            try
            {
                using (BarCodeReader reader = new BarCodeReader(file, DecodeType.Code128))
                {
                    // Enable minimal XDimension mode and set a low threshold
                    reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
                    reader.QualitySettings.MinimalXDimension = 1f;
                    BarCodeResult[] results = reader.ReadBarCodes();
                    totalFoundMinimal += results.Length;
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Failed to read {file}: {ex.Message}");
            }
        }
        swMinimal.Stop();
        Console.WriteLine($"UseMinimalXDimension - Barcodes read: {totalFoundMinimal}, Time: {swMinimal.ElapsedMilliseconds} ms");

        // Cleanup temporary files and folder
        foreach (string file in barcodeFiles)
        {
            try { File.Delete(file); } catch { }
        }
        try { Directory.Delete(tempFolder, true); } catch { }
    }
}