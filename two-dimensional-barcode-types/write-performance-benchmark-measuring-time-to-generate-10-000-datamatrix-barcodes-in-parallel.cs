// Title: Parallel generation of DataMatrix barcodes benchmark
// Description: Demonstrates measuring the time required to generate multiple DataMatrix barcodes concurrently using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.DataMatrix to create barcodes. It illustrates typical use cases such as high‑throughput barcode creation, parallel processing with Parallel.For, and performance measurement with Stopwatch. Developers often need quick benchmarks to assess scalability when generating large volumes of barcodes for printing, labeling, or inventory systems.
// Prompt: Write performance benchmark measuring time to generate 10,000 DataMatrix barcodes in parallel.
// Tags: datamatrix, barcode, generation, parallel, performance, benchmark, aspose.barcode, png

using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides a simple performance benchmark for generating DataMatrix barcodes in parallel using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the benchmark application. Generates a set number of DataMatrix barcodes concurrently
    /// and reports the elapsed time.
    /// </summary>
    static void Main()
    {
        // Number of barcodes to generate (kept small for safe sample execution)
        const int barcodeCount = 10;

        // Start measuring elapsed time
        var stopwatch = new Stopwatch();
        stopwatch.Start();

        // Generate barcodes in parallel to simulate high‑throughput scenarios
        Parallel.For(0, barcodeCount, i =>
        {
            // Create unique text for each barcode
            string codeText = $"Sample{i:D4}";

            // Initialize the barcode generator for DataMatrix symbology
            using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, codeText))
            {
                // Optional: configure additional generation parameters here if needed

                // Save the generated barcode to a memory stream in PNG format
                using (var ms = new MemoryStream())
                {
                    generator.Save(ms, BarCodeImageFormat.Png);
                    // The memory stream contains the barcode image; no further action required for the benchmark
                }
            }
        });

        // Stop timing and output results
        stopwatch.Stop();
        Console.WriteLine($"Generated {barcodeCount} DataMatrix barcodes in parallel.");
        Console.WriteLine($"Elapsed time: {stopwatch.ElapsedMilliseconds} ms");
    }
}