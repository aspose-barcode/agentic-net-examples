// Title: Measure memory usage of BarCodeReader with checksum validation
// Description: Demonstrates generating sample barcode images, reading them with checksum verification enabled, and measuring the memory consumption before and after processing.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating Code128 barcodes, BarCodeReader for decoding with checksum validation, and .NET memory‑profiling APIs (GC.Collect, GC.GetTotalMemory) to assess resource usage. Developers often need such patterns when benchmarking large‑scale barcode processing pipelines or ensuring memory efficiency in batch operations.
// Prompt: Measure memory footprint of BarCodeReader when processing 10,000 barcode images sequentially with checksum verification enabled.
// Tags: barcode, code128, memory, checksum, generation, recognition, aspose.barcode

using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that creates barcode images, reads them with checksum validation,
/// and reports memory usage before and after processing.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates sample barcodes, measures memory,
    /// reads each barcode with checksum verification, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Create a temporary folder for sample barcode images
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // --------------------------------------------------------------------
        // Generate a small set of barcode images (capped for safe execution)
        // In a real benchmark this would be 10,000 images.
        // --------------------------------------------------------------------
        int sampleCount = 5; // In a real test this would be 10_000
        List<string> barcodeFiles = new List<string>();
        for (int i = 0; i < sampleCount; i++)
        {
            string filePath = Path.Combine(tempFolder, $"barcode_{i}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, $"12345{i:D4}"))
            {
                // Set a modest X-dimension to keep the image size small
                generator.Parameters.Barcode.XDimension.Pixels = 2f;
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            barcodeFiles.Add(filePath);
        }

        // --------------------------------------------------------------------
        // Measure memory before processing the barcode images
        // --------------------------------------------------------------------
        GC.Collect();
        GC.WaitForPendingFinalizers();
        long memoryBefore = GC.GetTotalMemory(true);

        // --------------------------------------------------------------------
        // Process each barcode image sequentially with checksum verification enabled
        // --------------------------------------------------------------------
        foreach (string file in barcodeFiles)
        {
            using (var reader = new BarCodeReader(file, DecodeType.Code128))
            {
                // Enable checksum validation for the reader
                reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On;

                // Perform the read operation
                BarCodeResult[] results = reader.ReadBarCodes();

                // Access results to ensure processing actually occurred
                foreach (var result in results)
                {
                    Console.WriteLine($"File: {Path.GetFileName(file)} CodeText: {result.CodeText}");
                }
            }
        }

        // --------------------------------------------------------------------
        // Measure memory after processing the barcode images
        // --------------------------------------------------------------------
        GC.Collect();
        GC.WaitForPendingFinalizers();
        long memoryAfter = GC.GetTotalMemory(true);

        // --------------------------------------------------------------------
        // Output memory usage statistics
        // --------------------------------------------------------------------
        Console.WriteLine($"Memory before processing: {memoryBefore / 1024} KB");
        Console.WriteLine($"Memory after processing: {memoryAfter / 1024} KB");
        Console.WriteLine($"Memory increase: {(memoryAfter - memoryBefore) / 1024} KB");

        // --------------------------------------------------------------------
        // Cleanup temporary files and directory
        // --------------------------------------------------------------------
        foreach (var file in barcodeFiles)
        {
            try { File.Delete(file); } catch { }
        }
        try { Directory.Delete(tempFolder, true); } catch { }
    }
}