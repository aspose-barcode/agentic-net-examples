// Title: Profiling AllowIncorrectBarcodes Impact on Scanning Performance
// Description: Generates a set of Code128 barcodes, creates corrupted copies, and measures the time required to read them with AllowIncorrectBarcodes set to true and false.
// Category-Description: This example belongs to the Aspose.BarCode scanning performance category. It showcases the use of BarCodeReader, QualitySettings, and the AllowIncorrectBarcodes flag to evaluate how tolerant scanning affects CPU load and throughput. Developers working with high‑volume barcode capture often need to balance accuracy against speed, making this pattern useful for benchmarking and tuning.
// Prompt: Profile the impact of AllowIncorrectBarcodes on overall CPU load during continuous scanning.
// Tags: barcode, code128, scanning, performance, allowincorrectbarcodes, qualitysettings, aspose.barcode

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates profiling the effect of the AllowIncorrectBarcodes setting on barcode scanning performance.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates barcodes, corrupts them, scans with different AllowIncorrectBarcodes settings, and reports timing.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for sample barcodes
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeProfile_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate original barcodes
        List<string> originalFiles = new List<string>();
        for (int i = 0; i < 5; i++)
        {
            string text = "CODE" + i.ToString("D3");
            string filePath = Path.Combine(tempFolder, $"barcode_{i}.png");
            GenerateBarcode(filePath, text);
            originalFiles.Add(filePath);
        }

        // Create corrupted versions of the generated barcodes
        List<string> corruptedFiles = new List<string>();
        foreach (string original in originalFiles)
        {
            string corruptedPath = Path.Combine(tempFolder, Path.GetFileNameWithoutExtension(original) + "_corrupt.png");
            CorruptImage(original, corruptedPath);
            corruptedFiles.Add(corruptedPath);
        }

        // Scan corrupted images without allowing incorrect barcodes
        var resultFalse = ScanImages(corruptedFiles, false);
        Console.WriteLine($"AllowIncorrectBarcodes: false | Time: {resultFalse.ElapsedMilliseconds} ms | Barcodes read: {resultFalse.TotalBarcodes}");

        // Scan corrupted images while allowing incorrect barcodes
        var resultTrue = ScanImages(corruptedFiles, true);
        Console.WriteLine($"AllowIncorrectBarcodes: true  | Time: {resultTrue.ElapsedMilliseconds} ms | Barcodes read: {resultTrue.TotalBarcodes}");

        // Cleanup temporary files and folder
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }

    /// <summary>
    /// Generates a Code128 barcode image and saves it to the specified path.
    /// </summary>
    /// <param name="path">File path where the barcode image will be saved.</param>
    /// <param name="codeText">Text to encode in the barcode.</param>
    static void GenerateBarcode(string path, string codeText)
    {
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Minimal configuration: set X-dimension for readability
            generator.Parameters.Barcode.XDimension.Point = 2f;
            generator.Save(path, BarCodeImageFormat.Png);
        }
    }

    /// <summary>
    /// Corrupts an existing barcode image by drawing a black rectangle over a portion of it.
    /// </summary>
    /// <param name="sourcePath">Path to the original barcode image.</param>
    /// <param name="destPath">Path where the corrupted image will be saved.</param>
    static void CorruptImage(string sourcePath, string destPath)
    {
        using (var bitmap = new Bitmap(sourcePath))
        {
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Draw a black rectangle covering part of the barcode to simulate damage
                var rect = new Rectangle(0, 0, bitmap.Width / 4, bitmap.Height / 4);
                graphics.FillRectangle(Brushes.Black, rect);
            }
            bitmap.Save(destPath, ImageFormat.Png);
        }
    }

    /// <summary>
    /// Holds the result of a scanning operation: elapsed time and total barcodes detected.
    /// </summary>
    struct ScanResult
    {
        public long ElapsedMilliseconds;
        public int TotalBarcodes;
    }

    /// <summary>
    /// Scans a collection of image files and measures the time taken.
    /// </summary>
    /// <param name="files">List of image file paths to scan.</param>
    /// <param name="allowIncorrect">If true, the reader will accept barcodes that do not fully meet specification checks.</param>
    /// <returns>A <see cref="ScanResult"/> containing elapsed milliseconds and total barcodes read.</returns>
    static ScanResult ScanImages(List<string> files, bool allowIncorrect)
    {
        int totalBarcodes = 0;
        var stopwatch = Stopwatch.StartNew();

        foreach (string file in files)
        {
            if (!File.Exists(file))
                continue;

            using (var reader = new BarCodeReader(file, DecodeType.AllSupportedTypes))
            {
                // Use a high‑performance preset for baseline speed
                reader.QualitySettings = QualitySettings.HighPerformance;
                reader.QualitySettings.AllowIncorrectBarcodes = allowIncorrect;

                BarCodeResult[] results = reader.ReadBarCodes();
                totalBarcodes += results.Length;
            }
        }

        stopwatch.Stop();
        return new ScanResult { ElapsedMilliseconds = stopwatch.ElapsedMilliseconds, TotalBarcodes = totalBarcodes };
    }
}