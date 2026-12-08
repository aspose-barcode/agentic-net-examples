// Title: Code128 checksum validation confidence benchmark
// Description: Demonstrates generating a Code 128 barcode, then measuring recognition confidence and performance with default and forced checksum validation.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader for decoding them, focusing on checksum validation settings. Developers often need to evaluate confidence scores and processing speed when adjusting validation options for high‑throughput scanning scenarios.
// Prompt: Compare recognition confidence between default and forced checksum validation for Code 128 barcodes in a performance benchmark.
// Tags: code128, checksumvalidation, confidence, performance, benchmark, generation, recognition, aspose.barcode

using System;
using System.IO;
using System.Diagnostics;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates a performance benchmark comparing recognition confidence for Code 128 barcodes
/// using default and forced checksum validation settings.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a Code 128 barcode image, then reads it twice with different checksum validation modes,
    /// reporting confidence, reading quality, and elapsed time.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the benchmark files
        string tempFolder = Path.Combine(Path.GetTempPath(), "Code128Benchmark_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "code128.png");

        // Generate a Code128 barcode and save it as PNG
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to generate barcode image.");
            return;
        }

        // Read the barcode with default checksum validation
        ReadAndReport(barcodePath, ChecksumValidation.Default, "Default");

        // Read the barcode with forced checksum validation (On)
        ReadAndReport(barcodePath, ChecksumValidation.On, "On");
    }

    /// <summary>
    /// Reads a barcode image using the specified checksum validation mode and writes the results.
    /// </summary>
    /// <param name="imagePath">Path to the barcode image file.</param>
    /// <param name="validationMode">Checksum validation mode to apply during reading.</param>
    /// <param name="label">Label used in console output to identify the validation mode.</param>
    static void ReadAndReport(string imagePath, ChecksumValidation validationMode, string label)
    {
        // Initialize the barcode reader for Code128 symbology
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            // Apply the requested checksum validation setting
            reader.BarcodeSettings.ChecksumValidation = validationMode;

            // Measure the time taken to read the barcode(s)
            Stopwatch sw = Stopwatch.StartNew();
            BarCodeResult[] results = reader.ReadBarCodes();
            sw.Stop();

            // Handle case where no barcode was detected
            if (results.Length == 0)
            {
                Console.WriteLine($"{label} validation: No barcode detected.");
                return;
            }

            // Output detailed information for each detected barcode
            foreach (BarCodeResult result in results)
            {
                Console.WriteLine($"{label} validation:");
                Console.WriteLine($"  Confidence      : {result.Confidence}");
                Console.WriteLine($"  ReadingQuality  : {result.ReadingQuality}");
                Console.WriteLine($"  Time (ms)       : {sw.ElapsedMilliseconds}");
                Console.WriteLine($"  CodeText        : {result.CodeText}");
                Console.WriteLine($"  CodeTypeName    : {result.CodeTypeName}");
            }
        }
    }
}