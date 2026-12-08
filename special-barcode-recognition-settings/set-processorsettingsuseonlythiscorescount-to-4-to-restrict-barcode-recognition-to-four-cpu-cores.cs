// Title: Restrict barcode recognition to a specific number of CPU cores
// Description: Demonstrates how to generate a Code128 barcode, save it as PNG, and configure Aspose.BarCode recognition to use only four CPU cores for processing.
// Category-Description: This example belongs to the Aspose.BarCode processing configuration category, illustrating the use of BarCodeReader.ProcessorSettings to control multi‑core utilization. It shows how to limit core usage, disable additional threads, and measure recognition performance—common tasks when optimizing barcode scanning in high‑throughput or resource‑constrained environments. Developers working with barcode generation and recognition often need to fine‑tune CPU consumption for scalability and cost efficiency.
// Prompt: Set ProcessorSettings.UseOnlyThisCoresCount to 4 to restrict barcode recognition to four CPU cores.
// Tags: barcode, code128, core limitation, multithreading, performance, aspnet, aspose.barcode, generation, recognition

using System;
using System.IO;
using System.Diagnostics;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates a Code128 barcode, saves it to a temporary file,
/// and reads it back while restricting the recognition process to four CPU cores.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for the sample barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "sample.png");

        // Generate a simple Code128 barcode and save it to a file
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Restrict barcode recognition to exactly 4 CPU cores
        BarCodeReader.ProcessorSettings.UseAllCores = false;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 4;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 0;

        // Verify the barcode image exists before attempting to read
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image not found.");
            return;
        }

        // Read the barcode using the specified core restriction and measure performance
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            Stopwatch watch = Stopwatch.StartNew();
            var results = reader.ReadBarCodes();
            watch.Stop();

            Console.WriteLine($"Barcodes read: {results.Length}, Recognition time: {watch.ElapsedMilliseconds} ms");
            foreach (var result in results)
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }
        }

        // Clean up temporary files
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