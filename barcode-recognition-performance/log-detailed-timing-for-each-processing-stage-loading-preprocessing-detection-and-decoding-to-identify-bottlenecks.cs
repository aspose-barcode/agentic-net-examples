// Title: Barcode processing timing example
// Description: Demonstrates measuring and logging the time taken for loading, preprocessing, detection, and decoding of a barcode image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, showcasing how to create a QR code with BarcodeGenerator, read it with BarCodeReader, and retrieve results via BarCodeResult. Developers often need to benchmark these stages to optimize performance in scanning applications, batch processing, or real‑time systems.
// Prompt: Log detailed timing for each processing stage—loading, preprocessing, detection, and decoding—to identify bottlenecks.
// Tags: barcode, timing, performance, generation, recognition, qrcode, aspose.barcode

using System;
using System.Diagnostics;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates timing of barcode generation, loading, preprocessing, detection, and decoding using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR code, measures each processing stage, and outputs timing information.
    /// </summary>
    static void Main()
    {
        // Create a temporary directory for the generated barcode image
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeTiming_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        string barcodePath = Path.Combine(tempDir, "sample.png");

        // Stage: Generation (not timed, just to have an image)
        try
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample123"))
            {
                generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;
                generator.Parameters.Barcode.XDimension.Point = 2f;
                generator.Save(barcodePath, BarCodeImageFormat.Png);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating barcode: {ex.Message}");
            return;
        }

        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image not found.");
            return;
        }

        // Stage: Loading
        Stopwatch sw = new Stopwatch();
        sw.Start();
        byte[] imageBytes;
        try
        {
            imageBytes = File.ReadAllBytes(barcodePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading image: {ex.Message}");
            return;
        }
        sw.Stop();
        Console.WriteLine($"Loading time: {sw.ElapsedMilliseconds} ms");

        // Stage: Preprocessing (reader setup and quality settings)
        sw.Restart();
        BarCodeReader reader;
        try
        {
            using (var ms = new MemoryStream(imageBytes))
            {
                reader = new BarCodeReader(ms, DecodeType.AllSupportedTypes);
                // Apply quality settings as preprocessing
                reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.Normal;
                reader.QualitySettings.Deconvolution = DeconvolutionMode.Fast;
                // Keep the reader for later stages
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error initializing reader: {ex.Message}");
            return;
        }
        sw.Stop();
        Console.WriteLine($"Preprocessing time: {sw.ElapsedMilliseconds} ms");

        // Stage: Detection (reading barcodes)
        sw.Restart();
        BarCodeResult[] results;
        try
        {
            results = reader.ReadBarCodes();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during detection: {ex.Message}");
            reader.Dispose();
            return;
        }
        sw.Stop();
        Console.WriteLine($"Detection time: {sw.ElapsedMilliseconds} ms");

        // Stage: Decoding (extracting code texts)
        sw.Restart();
        foreach (var result in results)
        {
            // Accessing CodeText forces decoding if not already done
            string codeText = result.CodeText;
            Console.WriteLine($"Detected [{result.CodeTypeName}]: {codeText}");
        }
        sw.Stop();
        Console.WriteLine($"Decoding time: {sw.ElapsedMilliseconds} ms");

        // Cleanup
        reader.Dispose();
        try
        {
            Directory.Delete(tempDir, true);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }
}