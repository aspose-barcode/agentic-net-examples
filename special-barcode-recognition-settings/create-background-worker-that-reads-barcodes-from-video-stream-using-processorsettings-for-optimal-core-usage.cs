// Title: Read barcodes from a video stream using a background worker
// Description: Demonstrates how to generate sample barcode images, treat them as video frames, and decode them concurrently with a BackgroundWorker and ProcessorSettings.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing multi‑core processing with BarCodeReader. It highlights the use of ProcessorSettings for optimal core utilization, BackgroundWorker for asynchronous execution, and typical scenarios such as scanning barcodes from video streams or camera feeds. Developers often need to decode many images quickly, and this pattern provides a scalable solution.
// Prompt: Create a background worker that reads barcodes from a video stream using ProcessorSettings for optimal core usage.
// Tags: barcode, code128, backgroundworker, videostream, multithreading, processorsettings, aspnet, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates reading barcodes from a simulated video stream using a BackgroundWorker and ProcessorSettings for multi‑core optimization.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample barcode frames, configures multi‑core processing, and decodes each frame asynchronously.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for sample barcode images (simulated video frames)
        string tempFolder = Path.Combine(Path.GetTempPath(), "VideoBarcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate sample barcode images
        List<string> frameFiles = new List<string>();
        for (int i = 1; i <= 5; i++)
        {
            string filePath = Path.Combine(tempFolder, $"frame_{i}.png");
            string codeText = $"Frame{i}";
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            frameFiles.Add(filePath);
        }

        // Configure ProcessorSettings for optimal core usage
        BarCodeReader.ProcessorSettings.UseAllCores = true;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = Environment.ProcessorCount * 2;

        // Set up a BackgroundWorker to read barcodes from the simulated video stream
        using (var worker = new BackgroundWorker())
        {
            var completedEvent = new ManualResetEventSlim(false);

            // DoWork handler processes each frame sequentially on a background thread
            worker.DoWork += (sender, e) =>
            {
                var files = (List<string>)e.Argument;
                for (int index = 0; index < files.Count; index++)
                {
                    string path = files[index];
                    BaseDecodeType decodeType = DecodeType.AllSupportedTypes;
                    using (var reader = new BarCodeReader(path, decodeType))
                    {
                        BarCodeResult[] results = reader.ReadBarCodes();
                        foreach (var result in results)
                        {
                            Console.WriteLine($"Frame {index + 1}: {result.CodeTypeName} - {result.CodeText}");
                        }
                    }
                }
            };

            // Signal completion when background work finishes
            worker.RunWorkerCompleted += (sender, e) => { completedEvent.Set(); };

            // Start asynchronous processing
            worker.RunWorkerAsync(frameFiles);

            // Wait for the background work to finish (with a reasonable timeout)
            completedEvent.Wait(TimeSpan.FromSeconds(30));
        }

        // Clean up temporary files and folder
        try
        {
            foreach (var file in frameFiles)
            {
                if (File.Exists(file))
                {
                    File.Delete(file);
                }
            }
            if (Directory.Exists(tempFolder))
            {
                Directory.Delete(tempFolder, true);
            }
        }
        catch
        {
            // Ignored - cleanup failures should not crash the program
        }
    }
}