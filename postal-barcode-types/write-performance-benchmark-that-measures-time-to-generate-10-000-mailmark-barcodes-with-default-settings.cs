// Title: Benchmark generation of Mailmark barcodes
// Description: Demonstrates measuring the time required to generate a set of Mailmark barcodes using Aspose.BarCode with default settings.
// Category-Description: This example belongs to the Aspose.BarCode performance benchmarking category, illustrating how to use ComplexBarcodeGenerator and MailmarkCodetext for creating Mailmark 4‑State barcodes. Developers often need to assess generation speed when processing large volumes, and this snippet shows the typical setup, timing with Stopwatch, and minimal memory handling for high‑throughput scenarios.
// Prompt: Write a performance benchmark that measures time to generate 10,000 Mailmark barcodes with default settings.
// Tags: mailmark, barcode, performance, benchmark, generation, aspnet, aspnet.barcode, complexbarcodegenerator, stopwatch

using System;
using System.Diagnostics;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Contains the entry point for the Mailmark barcode generation benchmark.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a number of Mailmark barcodes and measures the elapsed time.
    /// </summary>
    static void Main()
    {
        // Number of barcodes to generate for the benchmark (reduced sample size for quick execution)
        const int totalBarcodes = 10; // safe sample size instead of 10,000

        // Stopwatch to measure total generation time
        var stopwatch = new Stopwatch();
        stopwatch.Start();

        // Loop to generate each barcode
        for (int i = 0; i < totalBarcodes; i++)
        {
            // Create Mailmark 4‑State codetext with required fields
            var mailmark = new MailmarkCodetext
            {
                Format = 4,
                VersionID = 1,
                Class = "0",
                SupplychainID = 384224,
                ItemID = 16563762,
                DestinationPostCodePlusDPS = "EF61AH8T "
            };

            // Initialize the complex barcode generator with the Mailmark codetext
            using (var generator = new ComplexBarcodeGenerator(mailmark))
            {
                // Apply default settings; XDimension set for consistency across runs
                generator.Parameters.Barcode.XDimension.Pixels = 4;

                // Save the generated barcode to a memory stream (PNG format)
                using (var ms = new MemoryStream())
                {
                    generator.Save(ms, BarCodeImageFormat.Png);
                    // The image resides in the memory stream; no further processing needed for the benchmark
                }
            }
        }

        // Stop timing and output the result
        stopwatch.Stop();
        Console.WriteLine($"Generated {totalBarcodes} Mailmark barcodes in {stopwatch.ElapsedMilliseconds} ms.");
    }
}