// Title: Adjust .NET ThreadPool Settings and Read Barcode with Aspose.BarCode
// Description: Demonstrates how to configure the .NET ThreadPool minimum and maximum thread counts, generate a Code128 barcode image, and recognize it using Aspose.BarCode APIs.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader for decoding them. Developers often need to adjust ThreadPool settings for performance tuning when processing many barcode images concurrently, making this pattern useful for high‑throughput scanning applications.
// Prompt: Adjust .NET ThreadPool minimum threads to 2 and maximum threads to 8 before creating BarCodeReader instances.
// Tags: barcode, code128, generation, recognition, threadpool, aspose.barcode, csharp

using System;
using System.IO;
using System.Threading;
using System.Diagnostics;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates ThreadPool configuration, barcode generation, and barcode recognition using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the sample. Sets ThreadPool limits, creates a barcode image, reads it, and cleans up resources.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Configure .NET ThreadPool: set minimum to 2 and maximum to 8 worker threads.
        // --------------------------------------------------------------------
        int workerThreads, completionPortThreads;
        ThreadPool.GetMinThreads(out workerThreads, out completionPortThreads);
        ThreadPool.SetMinThreads(2, completionPortThreads);
        ThreadPool.GetMaxThreads(out workerThreads, out completionPortThreads);
        ThreadPool.SetMaxThreads(8, completionPortThreads);

        // --------------------------------------------------------------------
        // Prepare a temporary directory to store the generated barcode image.
        // --------------------------------------------------------------------
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string imagePath = Path.Combine(tempDir, "sample.png");

        // --------------------------------------------------------------------
        // Generate a simple Code128 barcode and save it as a PNG file.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image was created successfully.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // --------------------------------------------------------------------
        // Read the barcode from the generated image using BarCodeReader.
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            Stopwatch watch = Stopwatch.StartNew();
            reader.ReadBarCodes();
            watch.Stop();

            Console.WriteLine($"Barcodes read: {reader.FoundCount}, Recognition time: {watch.ElapsedMilliseconds} ms");
            foreach (var result in reader.FoundBarCodes)
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }
        }

        // --------------------------------------------------------------------
        // Clean up temporary files and directory.
        // --------------------------------------------------------------------
        try
        {
            File.Delete(imagePath);
            Directory.Delete(tempDir);
        }
        catch
        {
            // Ignored: cleanup failures are non‑critical for this demo.
        }
    }
}