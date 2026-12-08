// Title: Benchmark Memory Usage of MaxiCode vs DataMatrix Barcode Generation
// Description: Demonstrates how to measure and compare the memory allocated when generating MaxiCode and DataMatrix barcodes using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with different BaseEncodeType implementations. Typical use cases include performance testing, resource profiling, and selecting optimal barcode symbologies for high‑throughput applications. Developers often need to benchmark memory and CPU consumption when creating barcodes in bulk.
// Prompt: Create a benchmark comparing memory usage of barcode generation for MaxiCode versus DataMatrix.
// Tags: barcode symbology, benchmark, memory, maxicode, datamatrix, aspose.barcode, generation

using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides a simple benchmark that compares memory consumption of generating MaxiCode and DataMatrix barcodes.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that runs the benchmark and outputs memory usage results.
    /// </summary>
    static void Main()
    {
        const int sampleCount = 5;

        // Create a temporary folder to store generated barcode images
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeBenchmark_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Benchmark MaxiCode generation
        Console.WriteLine("Benchmarking MaxiCode generation...");
        long maxiMemory = BenchmarkEncodeType(EncodeTypes.MaxiCode, sampleCount, tempDir);
        Console.WriteLine($"MaxiCode total memory allocated: {maxiMemory:N0} bytes");

        // Benchmark DataMatrix generation
        Console.WriteLine("Benchmarking DataMatrix generation...");
        long dmMemory = BenchmarkEncodeType(EncodeTypes.DataMatrix, sampleCount, tempDir);
        Console.WriteLine($"DataMatrix total memory allocated: {dmMemory:N0} bytes");

        // Cleanup temporary files
        try { Directory.Delete(tempDir, true); } catch { /* ignore cleanup errors */ }
    }

    /// <summary>
    /// Generates a series of barcodes of the specified type, measures memory before and after, and returns the difference.
    /// </summary>
    /// <param name="encodeType">The barcode symbology to generate (e.g., MaxiCode or DataMatrix).</param>
    /// <param name="count">Number of barcode samples to create.</param>
    /// <param name="outputFolder">Folder where generated images are saved.</param>
    /// <returns>Total memory allocated during the generation process (in bytes).</returns>
    static long BenchmarkEncodeType(BaseEncodeType encodeType, int count, string outputFolder)
    {
        // Force a full garbage collection before measurement to get a clean baseline
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        long memoryBefore = GC.GetTotalMemory(true);

        for (int i = 0; i < count; i++)
        {
            string codeText = $"Sample{i + 1}";
            string filePath = Path.Combine(outputFolder, $"{encodeType.GetType().Name}_{i}.png");

            // Create a barcode generator for the current encode type and text
            using (var generator = new BarcodeGenerator(encodeType, codeText))
            {
                // Apply common settings
                generator.Parameters.Barcode.XDimension.Pixels = 10f;
                generator.Parameters.Resolution = 300f;

                // Apply symbology‑specific settings
                if (encodeType == EncodeTypes.MaxiCode)
                {
                    // Optional MaxiCode specific settings
                    generator.Parameters.Barcode.MaxiCode.AspectRatio = 1.0f;
                }
                else if (encodeType == EncodeTypes.DataMatrix)
                {
                    // Optional DataMatrix specific settings
                    generator.Parameters.Barcode.DataMatrix.Version = DataMatrixVersion.ECC200_32x32;
                    generator.Parameters.Barcode.DataMatrix.EccType = DataMatrixEccType.Ecc200;
                }

                // Save barcode to a memory stream in PNG format
                using (var ms = new MemoryStream())
                {
                    generator.Save(ms, BarCodeImageFormat.Png);

                    // Write the memory stream to a file for verification (optional)
                    using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                    {
                        ms.Position = 0;
                        ms.CopyTo(fileStream);
                    }
                }
            }
        }

        // Force GC again to obtain a more accurate post‑generation memory measurement
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        long memoryAfter = GC.GetTotalMemory(true);
        return memoryAfter - memoryBefore;
    }
}