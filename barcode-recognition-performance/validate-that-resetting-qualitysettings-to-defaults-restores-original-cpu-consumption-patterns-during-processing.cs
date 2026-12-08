// Title: Demonstrate resetting QualitySettings to default and measuring CPU impact
// Description: This example generates a Code128 barcode, processes it with high-quality settings, then resets to normal quality to compare processing times and CPU usage.
// Category-Description: Shows how to use Aspose.BarCode's QualitySettings with BarcodeGenerator and BarCodeReader. Typical for developers optimizing barcode scanning performance, illustrating the effect of HighQuality vs NormalQuality presets on CPU consumption. Useful for performance tuning in image processing pipelines.
// Prompt: Validate that resetting QualitySettings to defaults restores original CPU consumption patterns during processing.
// Tags: code128, quality-settings, png, barcodegenerator, barcodereader

using System;
using System.Diagnostics;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that measures the impact of different QualitySettings on barcode processing time.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates a barcode, processes it with different quality presets,
    /// and outputs timing results to demonstrate CPU consumption differences.
    /// </summary>
    static void Main()
    {
        // Generate a sample Code128 barcode image in memory (PNG format)
        byte[] barcodeImage;
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Test123"))
        {
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                barcodeImage = ms.ToArray();
            }
        }

        // Define the decode type that matches the generated barcode symbology
        BaseDecodeType decodeType = DecodeType.Code128;

        // Process the image using the HighQuality preset and record elapsed time
        long highQualityTime = ProcessImage(barcodeImage, decodeType, QualitySettings.HighQuality);
        Console.WriteLine($"HighQuality processing time: {highQualityTime} ms");

        // Reset to the default NormalQuality preset and process the image again
        long normalQualityTime = ProcessImage(barcodeImage, decodeType, QualitySettings.NormalQuality);
        Console.WriteLine($"NormalQuality (default) processing time: {normalQualityTime} ms");

        // Simple validation output comparing the two processing times
        if (normalQualityTime < highQualityTime)
        {
            Console.WriteLine("Resetting QualitySettings to defaults reduced CPU consumption as expected.");
        }
        else
        {
            Console.WriteLine("CPU consumption pattern did not change as expected.");
        }
    }

    /// <summary>
    /// Processes a barcode image using the specified decode type and quality preset,
    /// returning the elapsed time in milliseconds.
    /// </summary>
    /// <param name="imageBytes">Byte array containing the barcode image.</param>
    /// <param name="decodeType">The barcode symbology to decode.</param>
    /// <param name="preset">QualitySettings preset to apply during decoding.</param>
    /// <returns>Elapsed time in milliseconds for the decoding operation.</returns>
    static long ProcessImage(byte[] imageBytes, BaseDecodeType decodeType, QualitySettings preset)
    {
        // Create a memory stream from the image bytes for the reader
        using (var ms = new MemoryStream(imageBytes))
        {
            // Initialize the barcode reader with the specified decode type
            using (var reader = new BarCodeReader(ms, decodeType))
            {
                // Apply the desired quality settings preset
                reader.QualitySettings = preset;

                // Start timing the decoding operation
                var stopwatch = Stopwatch.StartNew();

                // Perform barcode detection
                var results = reader.ReadBarCodes();

                // Stop timing
                stopwatch.Stop();

                // Output the number of detected barcodes and the preset used
                Console.WriteLine($"Detected {results.Length} barcode(s) with preset {preset}.");

                // Return the elapsed time in milliseconds
                return stopwatch.ElapsedMilliseconds;
            }
        }
    }
}