// Title: Asynchronous vs Synchronous Barcode Scanning Latency Comparison
// Description: Demonstrates generating a Code128 barcode, then reading it synchronously and asynchronously to compare execution time.
// Category-Description: Shows Aspose.BarCode barcode generation and recognition, focusing on the BarCodeGenerator, BarCodeReader, and QualitySettings classes. Typical use cases include batch scanning and performance tuning where developers need to evaluate async wrappers for CPU‑bound recognition tasks. This example belongs to the barcode scanning performance optimization category, useful for developers searching for latency reduction techniques with Aspose.BarCode.
// Prompt: Implement asynchronous barcode scanning and measure latency reduction compared to synchronous calls.
// Tags: barcode symbology, scanning, performance, async, sync, code128, aspose.barcode, generation, recognition

using System;
using System.IO;
using System.Diagnostics;
using System.Threading.Tasks;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates barcode generation, synchronous and asynchronous scanning, and latency comparison using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it synchronously and asynchronously, and prints timing results.
    /// </summary>
    static async Task Main(string[] args)
    {
        // ------------------------------------------------------------
        // Prepare a temporary folder and file path for the barcode image
        // ------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "sample.png");

        // ------------------------------------------------------------
        // Generate a simple Code128 barcode and save it as PNG
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "AsposeDemo123"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // ------------------------------------------------------------
        // Synchronous barcode reading
        // ------------------------------------------------------------
        Stopwatch syncWatch = Stopwatch.StartNew();
        BaseDecodeType decodeAll = DecodeType.AllSupportedTypes;
        using (var syncReader = new BarCodeReader(barcodePath, decodeAll))
        {
            syncReader.QualitySettings = QualitySettings.NormalQuality;
            BarCodeResult[] syncResults = syncReader.ReadBarCodes();
            syncWatch.Stop();

            Console.WriteLine($"Synchronous read found {syncResults.Length} barcode(s) in {syncWatch.ElapsedMilliseconds} ms.");
            foreach (BarCodeResult result in syncResults)
            {
                Console.WriteLine($"  Type: {result.CodeTypeName}, Text: {result.CodeText}");
            }
        }

        // ------------------------------------------------------------
        // Asynchronous barcode reading (wrapped in Task.Run)
        // ------------------------------------------------------------
        Stopwatch asyncWatch = Stopwatch.StartNew();
        BarCodeResult[] asyncResults = await Task.Run(() =>
        {
            using (var asyncReader = new BarCodeReader(barcodePath, decodeAll))
            {
                asyncReader.QualitySettings = QualitySettings.NormalQuality;
                return asyncReader.ReadBarCodes();
            }
        });
        asyncWatch.Stop();

        Console.WriteLine($"Asynchronous read found {asyncResults.Length} barcode(s) in {asyncWatch.ElapsedMilliseconds} ms.");
        foreach (BarCodeResult result in asyncResults)
        {
            Console.WriteLine($"  Type: {result.CodeTypeName}, Text: {result.CodeText}");
        }

        // ------------------------------------------------------------
        // Cleanup temporary files and folder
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