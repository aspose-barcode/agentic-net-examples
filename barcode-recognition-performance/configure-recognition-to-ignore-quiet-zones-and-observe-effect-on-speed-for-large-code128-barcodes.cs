// Title: Ignore Quiet Zones in Code128 Barcode Recognition and Measure Performance
// Description: Demonstrates how to generate a large Code128 barcode, read it with default settings and a high‑performance preset, and observe the impact on recognition speed. The example notes that quiet zones are handled internally.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, illustrating barcode decoding using BarCodeReader with different QualitySettings. It showcases typical use cases such as performance tuning for large Code128 symbols, configuring deconvolution modes, and handling temporary files. Developers working with barcode scanning often need to adjust quality presets to balance speed and accuracy.
// Prompt: Configure recognition to ignore quiet zones and observe effect on speed for large Code128 barcodes.
// Tags: code128, barcode recognition, performance, quiet zones, aspose.barcode, highperformance, deconvolution

using System;
using System.Diagnostics;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates barcode generation and recognition performance testing,
/// focusing on quiet‑zone handling for large Code128 barcodes.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the demo. Generates a large Code128 barcode,
    /// reads it using default and high‑performance settings,
    /// and outputs timing information.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the output image path and a long Code128 text (100 characters)
        string barcodePath = Path.Combine(tempFolder, "large_code128.png");
        string codeText = new string('A', 100); // Large Code128 text

        // Generate a large Code128 barcode and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Prepare decode type for Code128
        BaseDecodeType decodeType = DecodeType.Code128;

        // Read with default settings and measure performance
        var defaultResult = ReadBarcode(barcodePath, decodeType, reader => { });
        Console.WriteLine($"Default Settings: Barcodes read = {defaultResult.Count}, Time = {defaultResult.ElapsedMilliseconds} ms");

        // Read with HighPerformance preset and fast deconvolution mode
        var highPerfResult = ReadBarcode(barcodePath, decodeType, reader =>
        {
            reader.QualitySettings = QualitySettings.HighPerformance;
            reader.QualitySettings.Deconvolution = DeconvolutionMode.Fast;
        });
        Console.WriteLine($"HighPerformance Preset: Barcodes read = {highPerfResult.Count}, Time = {highPerfResult.ElapsedMilliseconds} ms");

        // Note: Aspose.BarCode does not expose a direct property to ignore quiet zones.
        // The recognition engine handles quiet zones internally.

        // Clean up temporary files
        try
        {
            if (File.Exists(barcodePath))
                File.Delete(barcodePath);
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored - cleanup failure should not affect demo execution
        }
    }

    /// <summary>
    /// Reads barcodes from an image using the specified decode type and optional configuration.
    /// Returns the number of barcodes found and the elapsed time in milliseconds.
    /// </summary>
    /// <param name="imagePath">Path to the barcode image.</param>
    /// <param name="decodeType">The barcode symbology to decode.</param>
    /// <param name="configure">An action to configure the <see cref="BarCodeReader"/> before reading.</param>
    /// <returns>Tuple containing count of barcodes and elapsed milliseconds.</returns>
    private static (int Count, long ElapsedMilliseconds) ReadBarcode(string imagePath, BaseDecodeType decodeType, Action<BarCodeReader> configure)
    {
        var stopwatch = Stopwatch.StartNew();
        int count = 0;

        // Initialize the reader with the image and decode type
        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            // Apply any custom configuration (e.g., quality settings)
            configure(reader);

            // Perform the actual barcode reading
            BarCodeResult[] results = reader.ReadBarCodes();
            count = results?.Length ?? 0;
        }

        stopwatch.Stop();
        return (count, stopwatch.ElapsedMilliseconds);
    }
}