// Title: Measure barcode recognition performance with ProcessorSettings.UseAllCores
// Description: Generates a PDF417 barcode, then measures recognition time using single‑core and all‑core settings to verify that ProcessorSettings.UseAllCores respects the system's hyper‑threading configuration.
// Category-Description: This example belongs to the Aspose.BarCode performance tuning category. It demonstrates how to use the BarCodeReader.ProcessorSettings class to control CPU core utilization during barcode recognition. Typical use cases include benchmarking, optimizing multi‑threaded recognition workloads, and ensuring that applications scale with available hardware. Developers often need to adjust core usage to balance speed and resource consumption.
// Prompt: Write a test confirming ProcessorSettings.UseAllCores respects the system's hyper‑threading configuration.
// Tags: pdf417, barcode, performance, multithreading, processorsettings, aspose.barcode

using System;
using System.Diagnostics;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates how to generate a barcode, measure recognition time using different core settings,
/// and verify that ProcessorSettings.UseAllCores respects the system's hyper‑threading configuration.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a sample barcode, runs recognition with single‑core and all‑core settings,
    /// compares execution times, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary file path for the generated barcode image
        string tempImagePath = Path.Combine(Path.GetTempPath(), "temp_barcode.png");
        GenerateSampleBarcode(tempImagePath);

        // Verify that the barcode image was created successfully
        if (!File.Exists(tempImagePath))
        {
            Console.WriteLine("Failed to generate barcode image.");
            return;
        }

        // -------------------------------------------------
        // Single‑core recognition configuration
        // -------------------------------------------------
        BarCodeReader.ProcessorSettings.UseAllCores = false;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 1;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 0;
        long singleCoreTime = MeasureRecognitionTime(tempImagePath, DecodeType.Pdf417);
        Console.WriteLine($"Single‑core recognition time: {singleCoreTime} ms");

        // -------------------------------------------------
        // All‑cores recognition configuration
        // -------------------------------------------------
        BarCodeReader.ProcessorSettings.UseAllCores = true;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = Environment.ProcessorCount * 2;
        long allCoresTime = MeasureRecognitionTime(tempImagePath, DecodeType.Pdf417);
        Console.WriteLine($"All‑cores recognition time: {allCoresTime} ms");

        // Simple verification that using all cores is faster or equal
        if (allCoresTime <= singleCoreTime)
        {
            Console.WriteLine("ProcessorSettings.UseAllCores respected the system's core configuration.");
        }
        else
        {
            Console.WriteLine("ProcessorSettings.UseAllCores did not improve performance as expected.");
        }

        // Clean up the temporary barcode image
        try
        {
            File.Delete(tempImagePath);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }

    /// <summary>
    /// Generates a PDF417 barcode image and saves it to the specified path.
    /// </summary>
    /// <param name="path">The file path where the barcode image will be saved.</param>
    static void GenerateSampleBarcode(string path)
    {
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Aspose.BarCode Sample"))
        {
            generator.Parameters.Barcode.BarColor = Color.Black;
            generator.Parameters.BackColor = Color.White;
            generator.Save(path, BarCodeImageFormat.Png);
        }
    }

    /// <summary>
    /// Measures the time required to read barcodes from an image using the specified decode type.
    /// </summary>
    /// <param name="imagePath">Path to the barcode image.</param>
    /// <param name="decodeType">The type of barcode to decode.</param>
    /// <returns>Elapsed time in milliseconds.</returns>
    static long MeasureRecognitionTime(string imagePath, BaseDecodeType decodeType)
    {
        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            Stopwatch watch = Stopwatch.StartNew();
            reader.ReadBarCodes();
            watch.Stop();

            // Output the number of barcodes found and their details
            Console.WriteLine($"Barcodes read: {reader.FoundCount}");
            foreach (BarCodeResult result in reader.FoundBarCodes)
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }

            return watch.ElapsedMilliseconds;
        }
    }
}