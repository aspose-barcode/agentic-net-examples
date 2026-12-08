// Title: Compare recognition speed of 1D vs 2D barcodes using Aspose.BarCode
// Description: Demonstrates generating a Code128 1D barcode and a QR 2D barcode, then measuring the time required to recognize each using identical quality settings.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and QualitySettings for controlling recognition accuracy and speed. Typical use cases include performance benchmarking, selecting optimal symbologies, and tuning recognition parameters in high‑throughput scanning applications. Developers often need to compare different symbologies under the same settings to make informed decisions about barcode implementation.
// Prompt: Compare recognition speed of 1D barcodes versus 2D barcodes under identical QualitySettings.
// Tags: barcode symbology, recognition speed, quality settings, aspose.barcode, code128, qr, generation, recognition

using System;
using System.Diagnostics;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates measuring and comparing the recognition performance of 1D (Code128) and 2D (QR) barcodes
/// using identical quality settings with Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates barcodes, defines quality settings, and measures recognition times.
    /// </summary>
    static void Main()
    {
        // Text to encode in both barcodes
        string codeText = "1234567890";

        // Generate a 1D barcode (Code128) and obtain its PNG image as a byte array
        byte[] image1D = GenerateBarcode(EncodeTypes.Code128, codeText);

        // Generate a 2D barcode (QR) and obtain its PNG image as a byte array
        byte[] image2D = GenerateBarcode(EncodeTypes.QR, codeText);

        // Use the same quality preset for both recognitions to ensure a fair comparison
        var qualityPreset = QualitySettings.NormalQuality;

        // Measure and display recognition time for the 1D barcode
        long time1D = MeasureRecognitionTime(image1D, DecodeType.Code128, qualityPreset);
        Console.WriteLine($"1D (Code128) recognition time: {time1D} ms");

        // Measure and display recognition time for the 2D barcode
        long time2D = MeasureRecognitionTime(image2D, DecodeType.QR, qualityPreset);
        Console.WriteLine($"2D (QR) recognition time: {time2D} ms");
    }

    /// <summary>
    /// Generates a barcode image using the specified encoding type and text.
    /// </summary>
    /// <param name="encodeType">The symbology to encode (e.g., Code128, QR).</param>
    /// <param name="text">The data to encode in the barcode.</param>
    /// <returns>Byte array containing the PNG image of the generated barcode.</returns>
    static byte[] GenerateBarcode(BaseEncodeType encodeType, string text)
    {
        // Initialize the generator with the desired symbology and data
        using (var generator = new BarcodeGenerator(encodeType, text))
        {
            // Save the barcode to a memory stream in PNG format
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                return ms.ToArray(); // Return the image bytes
            }
        }
    }

    /// <summary>
    /// Measures the time required to recognize a barcode from an image using the specified decode type and quality settings.
    /// </summary>
    /// <param name="imageBytes">Byte array containing the barcode image.</param>
    /// <param name="decodeType">The expected symbology for decoding.</param>
    /// <param name="preset">QualitySettings preset to apply during recognition.</param>
    /// <returns>Elapsed time in milliseconds for the recognition operation.</returns>
    static long MeasureRecognitionTime(byte[] imageBytes, BaseDecodeType decodeType, QualitySettings preset)
    {
        // Load the image into a memory stream for the reader
        using (var ms = new MemoryStream(imageBytes))
        {
            // Initialize the reader for the specific barcode type
            using (var reader = new BarCodeReader(ms, decodeType))
            {
                // Apply identical quality settings for a fair performance comparison
                reader.QualitySettings = preset;

                // Start timing the recognition process
                var stopwatch = Stopwatch.StartNew();

                // Perform barcode detection
                var results = reader.ReadBarCodes();

                // Stop timing
                stopwatch.Stop();

                // Output the number of detected barcodes for verification purposes
                Console.WriteLine($"Detected {results.Length} barcode(s) for type {decodeType}");

                // Return elapsed time in milliseconds
                return stopwatch.ElapsedMilliseconds;
            }
        }
    }
}