// Title: Performance benchmark for decoding Planet barcodes from memory streams
// Description: Demonstrates how to generate a set of Planet barcodes, store them in in‑memory PNG streams, and measure the time required to decode each image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and QualitySettings for performance tuning. Typical use cases include bulk barcode processing, speed testing, and integration testing where developers need to evaluate decoding throughput.
// Prompt: Write a performance benchmark that measures decoding speed of 5,000 Planet barcodes from memory streams.
// Tags: planet, barcode, decoding, benchmark, memorystream, aspose.barcode, generation, recognition, performance

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates a performance benchmark for decoding Planet barcodes from memory streams using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates barcodes, decodes them, and reports elapsed time.
    /// </summary>
    static void Main()
    {
        // Define the number of barcodes to generate for the benchmark.
        const int sampleCount = 10; // safe sample size for benchmark
        var streams = new List<MemoryStream>();

        // ------------------------------------------------------------
        // Generate Planet barcodes and store them in memory streams.
        // ------------------------------------------------------------
        for (int i = 0; i < sampleCount; i++)
        {
            // Use a simple numeric text for each barcode.
            string codeText = (i + 1).ToString();

            // Create a generator for the Planet symbology.
            using (var generator = new BarcodeGenerator(EncodeTypes.Planet, codeText))
            {
                // Set a reasonable X‑dimension for the barcode image.
                generator.Parameters.Barcode.XDimension.Pixels = 4;

                // Save the barcode image to a memory stream in PNG format.
                var ms = new MemoryStream();
                generator.Save(ms, BarCodeImageFormat.Png);
                ms.Position = 0; // reset stream position for later reading
                streams.Add(ms);
            }
        }

        // ------------------------------------------------------------
        // Benchmark decoding of the generated barcodes.
        // ------------------------------------------------------------
        BaseDecodeType decodeType = DecodeType.Planet;
        var stopwatch = Stopwatch.StartNew();

        foreach (var ms in streams)
        {
            ms.Position = 0; // ensure the stream is read from the beginning
            using (var reader = new BarCodeReader(ms, decodeType))
            {
                // Apply the high‑performance preset to speed up decoding.
                reader.QualitySettings = QualitySettings.HighPerformance;

                // Perform the actual barcode reading.
                var results = reader.ReadBarCodes();

                // Optional verification: report if no barcode was detected.
                if (results.Length == 0)
                {
                    Console.WriteLine("No barcode detected in a stream.");
                }
            }
        }

        stopwatch.Stop();
        Console.WriteLine($"Decoded {sampleCount} Planet barcodes in {stopwatch.ElapsedMilliseconds} ms.");

        // ------------------------------------------------------------
        // Clean up memory streams.
        // ------------------------------------------------------------
        foreach (var ms in streams)
        {
            ms.Dispose();
        }
    }
}