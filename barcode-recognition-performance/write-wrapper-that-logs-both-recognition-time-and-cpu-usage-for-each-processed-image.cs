// Title: Barcode Generation, Recognition, and Performance Logging Example
// Description: Demonstrates generating various barcode types, recognizing them, and logging both recognition elapsed time and CPU usage for each image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and System.Diagnostics tools for measuring performance. Developers often need to batch‑process images, capture timing metrics, and monitor CPU consumption when integrating barcode scanning into applications.
// Prompt: Write a wrapper that logs both recognition time and CPU usage for each processed image.
// Tags: barcode, generation, recognition, performance, cpu, timing, aspose.barcode, qr, code128, pdf417, datamatrix, aztec

using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates sample barcodes, reads them back, and logs recognition time and CPU usage for each image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates temporary barcode images, processes each image,
    /// measures performance metrics, and cleans up resources.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for sample barcodes
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define a list of barcode symbologies and associated text to encode
        var symbologies = new List<(BaseEncodeType encode, string text)>
        {
            (EncodeTypes.QR, "Sample QR"),
            (EncodeTypes.Code128, "CODE128123"),
            (EncodeTypes.Pdf417, "PDF417 Sample"),
            (EncodeTypes.DataMatrix, "DM12345"),
            (EncodeTypes.Aztec, "AztecDemo")
        };

        // Generate barcode images and collect file paths
        var files = new List<string>();
        foreach (var (encode, text) in symbologies)
        {
            string filePath = Path.Combine(tempFolder, $"{encode}_{Guid.NewGuid().ToString("N")}.png");
            using (var generator = new BarcodeGenerator(encode, text))
            {
                // Save the generated barcode as a PNG image
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            files.Add(filePath);
        }

        // Process each image: measure recognition time and CPU usage
        Console.WriteLine("Recognition results:");
        foreach (string file in files)
        {
            if (!File.Exists(file))
            {
                Console.WriteLine($"File not found: {file}");
                continue;
            }

            // Use all supported decode types for maximum compatibility
            BaseDecodeType decodeType = DecodeType.AllSupportedTypes;
            try
            {
                using (var reader = new BarCodeReader(file, decodeType))
                {
                    // Capture CPU time before recognition
                    var process = Process.GetCurrentProcess();
                    TimeSpan cpuBefore = process.TotalProcessorTime;

                    // Start stopwatch to measure elapsed (wall‑clock) time
                    Stopwatch sw = Stopwatch.StartNew();

                    try
                    {
                        // Perform barcode recognition
                        reader.ReadBarCodes();
                    }
                    catch (RecognitionAbortedException ex)
                    {
                        Console.WriteLine($"Recognition aborted for {Path.GetFileName(file)}: {ex.Message}");
                        continue;
                    }

                    // Stop timing
                    sw.Stop();
                    TimeSpan cpuAfter = process.TotalProcessorTime;

                    // Calculate CPU and elapsed times in milliseconds
                    double cpuMs = (cpuAfter - cpuBefore).TotalMilliseconds;
                    double elapsedMs = sw.Elapsed.TotalMilliseconds;

                    // Output summary of results
                    int found = reader.FoundCount;
                    Console.WriteLine($"File: {Path.GetFileName(file)}, Found: {found}, RecognitionTime: {elapsedMs:F2} ms, CPUTime: {cpuMs:F2} ms");

                    // List each decoded barcode
                    foreach (BarCodeResult result in reader.FoundBarCodes)
                    {
                        Console.WriteLine($"  {result.CodeTypeName}: {result.CodeText}");
                    }
                }
            }
            catch (ArgumentException)
            {
                Console.WriteLine($"Unable to load image: {Path.GetFileName(file)} (Image loading failed)");
            }
        }

        // Cleanup temporary folder and its contents
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore cleanup errors (e.g., files still in use)
        }
    }
}