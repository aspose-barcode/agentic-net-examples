// Title: Reset ProcessorSettings after multithreaded barcode recognition
// Description: Demonstrates generating barcode images, performing multithreaded barcode recognition, and resetting ProcessorSettings to their default values.
// Category-Description: This example belongs to the Aspose.BarCode multithreading and settings management category. It showcases key API classes such as BarcodeGenerator for barcode creation, BarCodeReader for barcode recognition, and the static ProcessorSettings for controlling threading behavior. Typical use cases include high‑performance barcode processing in batch jobs where developers need to fine‑tune CPU utilization and later restore default settings for subsequent operations.
// Prompt: Write a script that resets ProcessorSettings to default values after completing a multithreaded barcode job.
// Tags: barcode symbology, multithreading, processor settings, generation, recognition, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates barcode images, reads them using multithreaded settings,
/// and then restores the ProcessorSettings to their default values.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample files.
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeJob_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate sample barcode images and collect their file paths.
        List<string> barcodeFiles = new List<string>();
        for (int i = 1; i <= 5; i++)
        {
            string filePath = Path.Combine(tempFolder, $"barcode_{i}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, $"Sample{i}"))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            barcodeFiles.Add(filePath);
        }

        // Configure multithreaded recognition settings.
        BarCodeReader.ProcessorSettings.UseAllCores = true;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = Environment.ProcessorCount;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = Environment.ProcessorCount * 2;

        // Perform barcode reading for each generated file.
        foreach (string file in barcodeFiles)
        {
            using (var reader = new BarCodeReader(file, DecodeType.Code128))
            {
                var results = reader.ReadBarCodes();
                foreach (var result in results)
                {
                    Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                }
            }
        }

        // Reset ProcessorSettings to their default values.
        BarCodeReader.ProcessorSettings.UseAllCores = true; // default is true
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 0; // default
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 0; // default

        // Clean up temporary barcode image files.
        foreach (string file in barcodeFiles)
        {
            if (File.Exists(file))
            {
                File.Delete(file);
            }
        }

        // Remove the temporary folder.
        if (Directory.Exists(tempFolder))
        {
            Directory.Delete(tempFolder, true);
        }

        Console.WriteLine("Processing completed.");
    }
}