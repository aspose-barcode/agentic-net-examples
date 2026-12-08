// Title: Batch barcode reading with StripFNC disabled to retain FNC symbols
// Description: Demonstrates generating multiple Code128 barcodes containing FNC characters, then reading them in a batch while preserving the FNC symbols by setting StripFNC to false.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases how to use BarcodeGenerator to create barcodes, BarCodeReader to decode them, and how to configure BarcodeSettings (StripFNC) for batch processing scenarios. Developers often need to generate test barcodes, read large sets of images, and control FNC handling for applications such as inventory systems or data validation pipelines.
// Prompt: Create a batch process that reads multiple images with StripFNC false to keep FNC symbols.
// Tags: barcode symbology, batch processing, stripfnc, code128, image generation, recognition, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates batch generation and reading of Code128 barcodes with FNC symbols retained.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates temporary barcode images, reads them with StripFNC disabled, and cleans up.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for the batch
        string batchFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(batchFolder);

        // Prepare a list to hold the generated image file paths
        List<string> barcodeFiles = new List<string>();

        // Generate sample Code128 barcodes containing FNC symbols
        for (int i = 1; i <= 3; i++)
        {
            string filePath = Path.Combine(batchFolder, $"Code128FNC_{i}.png");
            // The string includes FNC1, FNC2, FNC3 characters (Unicode \u00F1, \u00F2, \u00F3)
            string codeText = "Aspose\u00F1\u00F2\u00F3";

            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Set barcode module size
                generator.Parameters.Barcode.XDimension.Pixels = 2f;
                // Save the barcode image as PNG
                generator.Save(filePath, BarCodeImageFormat.Png);
            }

            barcodeFiles.Add(filePath);
        }

        // Batch read the generated images with StripFNC set to false (keep FNC symbols)
        Console.WriteLine("Batch reading barcodes with StripFNC = false (FNC symbols retained):");
        foreach (string file in barcodeFiles)
        {
            if (!File.Exists(file))
            {
                Console.WriteLine($"File not found: {file}");
                continue;
            }

            try
            {
                using (BarCodeReader reader = new BarCodeReader(file, DecodeType.Code128))
                {
                    // Configure the reader to retain FNC symbols during decoding
                    reader.BarcodeSettings.StripFNC = false;
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        Console.WriteLine($"File: {Path.GetFileName(file)}");
                        Console.WriteLine($"  CodeType: {result.CodeTypeName}");
                        Console.WriteLine($"  CodeText: {result.CodeText}");
                    }
                }
            }
            catch (ArgumentException ex)
            {
                // Handles cases where the image cannot be loaded
                Console.WriteLine($"Failed to read '{file}': {ex.Message}");
            }
        }

        // Clean up: delete temporary files and folder
        foreach (string file in barcodeFiles)
        {
            try { File.Delete(file); } catch { }
        }
        try { Directory.Delete(batchFolder, true); } catch { }
    }
}