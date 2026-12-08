// Title: Video Frame Barcode Recognition with Average Processing Time Measurement
// Description: Demonstrates generating barcode images for video frames, recognizing each frame, and calculating the average recognition time.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, showcasing how to create barcodes, read them from image files, and measure performance. It is useful for developers processing video streams, extracting frames, and needing fast barcode detection. Typical use cases include inventory tracking, document scanning, and real‑time analytics where Code128 barcodes are common.
// Prompt: Run recognition on a video stream extracting one frame per second and record average processing time.
// Tags: code128, recognition, png, barcodegenerator, barcodereader, decodetype

using System;
using System.IO;
using System.Diagnostics;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that generates barcode images representing video frames,
/// reads each frame to recognize the barcode, and reports the average processing time.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for generated frames
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeVideoFrames_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate sample barcode images (one per second, 5 seconds total)
        int frameCount = 5;
        for (int i = 0; i < frameCount; i++)
        {
            string codeText = $"FRAME{i + 1}";
            string filePath = Path.Combine(tempFolder, $"frame{i + 1}.png");

            // Generate a Code128 barcode and save it as PNG
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
        }

        // Recognize each frame and measure processing time
        double totalMilliseconds = 0;
        BaseDecodeType decodeType = DecodeType.Code128;

        for (int i = 0; i < frameCount; i++)
        {
            string filePath = Path.Combine(tempFolder, $"frame{i + 1}.png");
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                continue;
            }

            // Start timing the recognition of the current frame
            Stopwatch watch = Stopwatch.StartNew();

            // Read barcodes from the image file
            using (var reader = new BarCodeReader(filePath, decodeType))
            {
                BarCodeResult[] results = reader.ReadBarCodes();

                // Output result for demonstration (optional)
                foreach (var result in results)
                {
                    Console.WriteLine($"Frame {i + 1}: {result.CodeTypeName} - {result.CodeText}");
                }
            }

            // Stop timing and accumulate elapsed time
            watch.Stop();
            totalMilliseconds += watch.Elapsed.TotalMilliseconds;
        }

        // Calculate and display the average recognition time per frame
        double averageMs = totalMilliseconds / frameCount;
        Console.WriteLine($"Processed {frameCount} frames. Average recognition time: {averageMs:F2} ms");

        // Clean up temporary files
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }
}