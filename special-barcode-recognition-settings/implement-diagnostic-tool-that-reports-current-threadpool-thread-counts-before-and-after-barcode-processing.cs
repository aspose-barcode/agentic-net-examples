// Title: ThreadPool Diagnostic for Barcode Generation and Recognition
// Description: Demonstrates how to capture ThreadPool thread counts before and after generating and reading a barcode using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode processing category, illustrating the use of BarcodeGenerator for creating barcodes and BarCodeReader for decoding them. It shows typical workflow steps—image generation, barcode decoding, and resource cleanup—while reporting ThreadPool statistics, a common need for performance monitoring in high‑throughput applications.
// Prompt: Implement a diagnostic tool that reports current ThreadPool thread counts before and after barcode processing.
// Tags: barcode, code128, generation, recognition, threadpool, diagnostics, aspose.barcode, png

using System;
using System.IO;
using System.Threading;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates ThreadPool diagnostics around barcode generation and recognition using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Prints ThreadPool info, generates a barcode, reads it, cleans up, and prints ThreadPool info again.
    /// </summary>
    static void Main()
    {
        // Report ThreadPool status before any barcode work
        PrintThreadPoolInfo("Before processing");

        // -------------------------------------------------
        // Generate a barcode image and save it to a temp file
        // -------------------------------------------------
        string barcodePath = Path.Combine(Path.GetTempPath(), "barcode_" + Guid.NewGuid().ToString("N") + ".png");
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set barcode appearance
            generator.Parameters.Barcode.BarColor = Color.Black;
            // Save as PNG
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // -------------------------------------------------
        // Read (decode) the generated barcode image
        // -------------------------------------------------
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            // Perform decoding
            reader.ReadBarCodes();
            // Output each decoded result
            foreach (BarCodeResult result in reader.FoundBarCodes)
            {
                Console.WriteLine($"Decoded: {result.CodeTypeName} - {result.CodeText}");
            }
        }

        // -------------------------------------------------
        // Clean up the temporary barcode file
        // -------------------------------------------------
        if (File.Exists(barcodePath))
        {
            File.Delete(barcodePath);
        }

        // Report ThreadPool status after barcode work
        PrintThreadPoolInfo("After processing");
    }

    /// <summary>
    /// Retrieves and prints the current ThreadPool thread counts.
    /// </summary>
    /// <param name="stage">Label indicating the point in execution (e.g., "Before processing").</param>
    static void PrintThreadPoolInfo(string stage)
    {
        // Get maximum thread pool limits
        ThreadPool.GetMaxThreads(out int maxWorker, out int maxIO);
        // Get currently available threads
        ThreadPool.GetAvailableThreads(out int availWorker, out int availIO);
        Console.WriteLine($"{stage} ThreadPool:");
        Console.WriteLine($"  Max Worker Threads: {maxWorker}");
        Console.WriteLine($"  Max IO Threads: {maxIO}");
        Console.WriteLine($"  Available Worker Threads: {availWorker}");
        Console.WriteLine($"  Available IO Threads: {availIO}");
    }
}