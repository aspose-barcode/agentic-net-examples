// Title: Barcode decoding with multithreaded fallback to single‑thread mode
// Description: Demonstrates generating a Code128 barcode, attempting to decode it using multithreaded processing, and falling back to single‑thread decoding when memory constraints prevent multithreaded execution.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader with ProcessorSettings to control threading behavior. Developers often need to balance performance and resource usage when decoding large batches of images; this snippet illustrates how to configure multithreading and implement a graceful fallback to single‑thread mode.
// Prompt: Implement a fallback decoder that switches to single‑thread mode if multithreaded processing exceeds memory limits.
// Tags: barcode, code128, multithreading, fallback, decoding, aspose.barcode, generation, recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates barcode generation, multithreaded decoding, and a fallback to single‑thread decoding using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, attempts multithreaded decoding, and falls back to single‑thread decoding if needed.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Create a temporary folder for sample files
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeFallback_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Path for the generated barcode image
        string barcodePath = Path.Combine(tempFolder, "sample.png");

        // --------------------------------------------------------------------
        // Generate a simple Code128 barcode and save it as PNG
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        string decodedText = null;
        bool readSuccess = false;

        // --------------------------------------------------------------------
        // Configure processor settings for multithreaded decoding
        // --------------------------------------------------------------------
        BarCodeReader.ProcessorSettings.UseAllCores = true;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = Environment.ProcessorCount;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = Environment.ProcessorCount * 2;

        // --------------------------------------------------------------------
        // Attempt to read the barcode using multithreaded processing
        // --------------------------------------------------------------------
        try
        {
            using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
            {
                var results = reader.ReadBarCodes();
                foreach (var result in results)
                {
                    decodedText = result.CodeText;
                    break; // Take the first result
                }
                readSuccess = true;
                Console.WriteLine("Multithreaded read succeeded.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Multithreaded read failed: {ex.Message}");
        }

        // --------------------------------------------------------------------
        // If multithreaded decoding failed, fall back to single‑thread mode
        // --------------------------------------------------------------------
        if (!readSuccess)
        {
            BarCodeReader.ProcessorSettings.UseAllCores = false;
            BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 1;
            BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 0;

            try
            {
                using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
                {
                    var results = reader.ReadBarCodes();
                    foreach (var result in results)
                    {
                        decodedText = result.CodeText;
                        break; // Take the first result
                    }
                    readSuccess = true;
                    Console.WriteLine("Single‑thread read succeeded.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Single‑thread read failed: {ex.Message}");
            }
        }

        // --------------------------------------------------------------------
        // Output the decoding result
        // --------------------------------------------------------------------
        if (readSuccess && decodedText != null)
        {
            Console.WriteLine($"Decoded text: {decodedText}");
        }
        else
        {
            Console.WriteLine("Failed to decode the barcode.");
        }

        // --------------------------------------------------------------------
        // Clean up temporary files and directories
        // --------------------------------------------------------------------
        try
        {
            if (File.Exists(barcodePath))
                File.Delete(barcodePath);
            if (Directory.Exists(tempFolder))
                Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program outcome
        }
    }
}