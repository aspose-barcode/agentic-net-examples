// Title: Feature Flag for Multithreaded Barcode Reading
// Description: Demonstrates enabling or disabling multithreaded barcode reading via a command‑line flag and processes a sample Code128 barcode.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, showcasing how to configure global multithreading settings (BarCodeReader.ProcessorSettings) for barcode decoding. Typical use cases include high‑throughput scanning scenarios where developers need to toggle parallel processing at startup. The example uses BarcodeGenerator for image creation and BarCodeReader for decoding, illustrating common patterns for performance tuning in barcode applications.
// Prompt: Implement a feature flag that enables or disables multithreaded barcode reading at application startup.
// Tags: code128, barcode generation, barcode recognition, png, barcodereader, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample console application that demonstrates a startup feature flag to control
/// multithreaded barcode reading using Aspose.BarCode APIs.
/// </summary>
class Program
{
    /// <summary>
    /// Application entry point. Parses a command‑line flag to enable or disable
    /// multithreaded decoding, generates a sample barcode image, reads it, and
    /// cleans up temporary resources.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument should be "true" to enable multithreading.</param>
    static void Main(string[] args)
    {
        // ------------------------------------------------------------
        // Determine whether multithreaded barcode reading should be enabled
        // ------------------------------------------------------------
        bool enableMultithread = args.Length > 0 && args[0].Equals("true", StringComparison.OrdinalIgnoreCase);

        // ------------------------------------------------------------
        // Apply global multithreading settings for BarCodeReader
        // ------------------------------------------------------------
        if (enableMultithread)
        {
            BarCodeReader.ProcessorSettings.UseAllCores = true;
            BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = Environment.ProcessorCount;
            BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = Environment.ProcessorCount * 2;
            Console.WriteLine("Multithreaded barcode reading ENABLED.");
        }
        else
        {
            BarCodeReader.ProcessorSettings.UseAllCores = false;
            BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 1;
            BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 1;
            Console.WriteLine("Multithreaded barcode reading DISABLED.");
        }

        // ------------------------------------------------------------
        // Create a temporary folder to store the generated barcode image
        // ------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "sample.png");

        // ------------------------------------------------------------
        // Generate a Code128 barcode image and save it as PNG
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // ------------------------------------------------------------
        // Verify that the image file was created successfully
        // ------------------------------------------------------------
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // ------------------------------------------------------------
        // Read the barcode using the previously configured multithreading settings
        // ------------------------------------------------------------
        BaseDecodeType decodeType = DecodeType.Code128;
        using (var reader = new BarCodeReader(barcodePath, decodeType))
        {
            BarCodeResult[] results = reader.ReadBarCodes();
            Console.WriteLine($"Barcodes read: {results.Length}");
            foreach (BarCodeResult result in results)
            {
                Console.WriteLine($"Type: {result.CodeTypeName}, Text: {result.CodeText}");
            }
        }

        // ------------------------------------------------------------
        // Clean up temporary files and directory
        // ------------------------------------------------------------
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program outcome
        }
    }
}