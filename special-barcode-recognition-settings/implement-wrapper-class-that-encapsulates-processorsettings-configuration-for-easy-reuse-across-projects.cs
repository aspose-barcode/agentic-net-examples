// Title: ProcessorSettings Wrapper Example for Aspose.BarCode
// Description: Demonstrates how to encapsulate Aspose.BarCode processor settings in a reusable wrapper class and apply it before barcode recognition.
// Category-Description: This example belongs to the Aspose.BarCode processing configuration category. It shows how to control multi‑threading behavior using the static BarCodeReader.ProcessorSettings class, which is essential for optimizing performance in high‑throughput barcode scanning scenarios. Developers commonly adjust core usage and thread limits via this API when integrating barcode generation and recognition into large‑scale .NET applications.
// Prompt: Implement a wrapper class that encapsulates ProcessorSettings configuration for easy reuse across projects.
// Tags: barcode symbology, processor settings, multithreading, generation, recognition, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Wrapper that centralizes configuration of <see cref="BarCodeReader.ProcessorSettings"/>.
/// Allows easy reuse of processor settings across different parts of an application.
/// </summary>
class ProcessorSettingsWrapper
{
    // Indicates whether all available CPU cores should be used.
    public bool UseAllCores { get; set; } = true;

    // Specifies the exact number of cores to use when <see cref="UseAllCores"/> is false.
    public int UseOnlyThisCoresCount { get; set; } = Environment.ProcessorCount;

    // Limits the number of additional threads that can be created beyond the core count.
    public int MaxAdditionalAllowedThreads { get; set; } = 0;

    /// <summary>
    /// Applies the configured values to <see cref="BarCodeReader.ProcessorSettings"/>.
    /// </summary>
    public void Apply()
    {
        BarCodeReader.ProcessorSettings.UseAllCores = UseAllCores;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = UseOnlyThisCoresCount;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = MaxAdditionalAllowedThreads;
    }
}

class Program
{
    /// <summary>
    /// Entry point of the sample. Generates a barcode, configures processor settings via the wrapper,
    /// reads the barcode, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for the sample barcode image.
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "sample.png");

        // Generate a simple Code128 barcode and save it as PNG.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Configure ProcessorSettings via the wrapper (disable multi‑core usage for demonstration).
        var settingsWrapper = new ProcessorSettingsWrapper
        {
            UseAllCores = false,
            UseOnlyThisCoresCount = 1,
            MaxAdditionalAllowedThreads = 0
        };
        settingsWrapper.Apply();

        // Read the generated barcode using the configured settings.
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            var results = reader.ReadBarCodes();
            foreach (var result in results)
            {
                Console.WriteLine($"Decoded CodeText: {result.CodeText}");
                Console.WriteLine($"Symbology: {result.CodeTypeName}");
            }
        }

        // Clean up temporary files.
        try
        {
            if (File.Exists(barcodePath))
                File.Delete(barcodePath);
            if (Directory.Exists(tempFolder))
                Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program exit.
        }
    }
}