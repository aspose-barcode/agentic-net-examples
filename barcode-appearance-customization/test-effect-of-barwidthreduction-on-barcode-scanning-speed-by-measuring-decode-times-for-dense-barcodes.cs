// Title: BarWidthReduction Impact on Barcode Decode Speed
// Description: Demonstrates how changing the BarWidthReduction property influences the time required to decode dense barcodes using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, showcasing the use of BarcodeGenerator, BarCodeReader, and QualitySettings. It helps developers evaluate performance trade‑offs when adjusting bar width reduction for high‑density symbologies such as Code128 and DataMatrix, a common need in batch processing and scanning optimization scenarios.
// Prompt: Test the effect of BarWidthReduction on barcode scanning speed by measuring decode times for dense barcodes.
// Tags: barcode, barwidthreduction, performance, decode, code128, datamatrix, generation, recognition, aspnet, aspose.barcode

using System;
using System.IO;
using System.Diagnostics;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates the effect of BarWidthReduction on barcode decoding performance for dense barcodes.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates barcodes with different BarWidthReduction values, measures decode times, and outputs results.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for generated images
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarWidthReductionTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define test cases for different symbologies and code lengths
        var testCases = new[]
        {
            new { Symbology = EncodeTypes.Code128, Decode = DecodeType.Code128, FileBase = "Code128", CodeText = new string('A', 100) },
            new { Symbology = EncodeTypes.DataMatrix, Decode = DecodeType.DataMatrix, FileBase = "DataMatrix", CodeText = new string('B', 200) }
        };

        // Bar width reduction values to test (in pixels)
        float[] reductions = { 0f, 4f };

        // Iterate over each test case and each reduction value
        foreach (var test in testCases)
        {
            foreach (float reduction in reductions)
            {
                string fileName = $"{test.FileBase}_BWR{reduction}.png";
                string filePath = Path.Combine(tempFolder, fileName);

                // Generate barcode with the specified BarWidthReduction
                using (var generator = new BarcodeGenerator(test.Symbology, test.CodeText))
                {
                    // Use a modest XDimension to keep the image reasonably sized
                    generator.Parameters.Barcode.XDimension.Pixels = 2f;
                    generator.Parameters.Barcode.BarWidthReduction.Pixels = reduction;
                    generator.Save(filePath, BarCodeImageFormat.Png);
                }

                // Measure and output decode time
                double elapsedMs = MeasureDecodeTime(filePath, test.Decode);
                Console.WriteLine($"{test.FileBase} | BarWidthReduction={reduction} px | DecodeTime={elapsedMs:F2} ms");
            }
        }

        // Cleanup temporary files (optional)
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
    /// Measures the time required to decode a barcode image using the specified decode type.
    /// </summary>
    /// <param name="imagePath">Path to the barcode image file.</param>
    /// <param name="decodeType">The decode type corresponding to the barcode symbology.</param>
    /// <returns>Elapsed time in milliseconds, or -1 if the file does not exist.</returns>
    static double MeasureDecodeTime(string imagePath, BaseDecodeType decodeType)
    {
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return -1;
        }

        // Initialize the reader with high‑performance settings for speed measurement
        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            reader.QualitySettings = QualitySettings.HighPerformance;

            var stopwatch = Stopwatch.StartNew();
            var results = reader.ReadBarCodes();
            stopwatch.Stop();

            // Output the number of detected barcodes for verification
            Console.WriteLine($"  Detected {results.Length} barcode(s) in {Path.GetFileName(imagePath)}");
            return stopwatch.Elapsed.TotalMilliseconds;
        }
    }
}