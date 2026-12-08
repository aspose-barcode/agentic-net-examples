// Title: Multi‑Threaded Mailmark Barcode Decoding Example
// Description: Demonstrates how to generate a batch of Mailmark barcodes, configure Aspose.BarCode's BarCodeReader for multi‑threaded processing, and decode the images efficiently.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on high‑performance decoding of Mailmark symbology. It showcases the use of BarCodeReader, ProcessorSettings, and QualitySettings classes to leverage all CPU cores for large image batches. Developers working with bulk barcode processing, especially Mailmark in logistics, can use this pattern to accelerate throughput.
// Prompt: Configure BarCodeReader for multi‑threaded processing to accelerate decoding of large Mailmark image batches.
// Tags: mailmark, barcode, multithreading, decoding, aspnet, aspose.barcode, processorsettings, qualitysettings

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Generates a temporary batch of Mailmark barcodes, configures the reader for multi‑threaded processing,
/// decodes each image, and cleans up the temporary files.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the generation, decoding, and cleanup steps.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // 1. Create a unique temporary folder to store the generated images.
        // --------------------------------------------------------------------
        string batchFolder = Path.Combine(Path.GetTempPath(), "MailmarkBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(batchFolder);

        // --------------------------------------------------------------------
        // 2. Prepare a list that will hold the full paths of the generated files.
        // --------------------------------------------------------------------
        List<string> imageFiles = new List<string>();

        // --------------------------------------------------------------------
        // 3. Generate a small set of sample Mailmark images.
        // --------------------------------------------------------------------
        for (int i = 0; i < 5; i++)
        {
            var mailmark = new MailmarkCodetext
            {
                Format = 4,                         // 4‑state Mailmark
                VersionID = 1,
                Class = "0",
                SupplychainID = 384224,
                ItemID = 16563762 + i,
                DestinationPostCodePlusDPS = "EF61AH8T "
            };

            // Use ComplexBarcodeGenerator to create the barcode image.
            using (var generator = new ComplexBarcodeGenerator(mailmark))
            {
                string filePath = Path.Combine(batchFolder, $"mailmark_{i}.png");
                generator.Save(filePath, BarCodeImageFormat.Png);
                imageFiles.Add(filePath);
            }
        }

        // --------------------------------------------------------------------
        // 4. Configure BarCodeReader to use all available CPU cores.
        // --------------------------------------------------------------------
        BarCodeReader.ProcessorSettings.UseAllCores = true;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = Environment.ProcessorCount;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = Environment.ProcessorCount * 2;

        // --------------------------------------------------------------------
        // 5. Decode each generated image using BarCodeReader.
        // --------------------------------------------------------------------
        foreach (string imagePath in imageFiles)
        {
            if (!File.Exists(imagePath))
            {
                Console.WriteLine($"File not found: {imagePath}");
                continue;
            }

            try
            {
                // Initialise the reader for Mailmark symbology.
                using (var reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
                {
                    // Apply a high‑performance quality preset.
                    reader.QualitySettings = QualitySettings.HighPerformance;

                    // Perform the actual decoding.
                    BarCodeResult[] results = reader.ReadBarCodes();

                    if (results.Length == 0)
                    {
                        Console.WriteLine($"[{Path.GetFileName(imagePath)}] No barcode detected (Mailmark recognition not supported).");
                    }
                    else
                    {
                        foreach (var result in results)
                        {
                            Console.WriteLine($"[{Path.GetFileName(imagePath)}] Type: {result.CodeTypeName}, Text: {result.CodeText}");
                        }
                    }
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error loading image '{imagePath}': {ex.Message}");
            }
        }

        // --------------------------------------------------------------------
        // 6. Cleanup: delete the temporary files and folder.
        // --------------------------------------------------------------------
        try
        {
            foreach (var file in imageFiles)
            {
                if (File.Exists(file))
                {
                    File.Delete(file);
                }
            }
            Directory.Delete(batchFolder, true);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Cleanup error: {ex.Message}");
        }
    }
}