// Title: Reset QualitySettings and Read Barcodes from Generated Images
// Description: Demonstrates generating Code128 barcode images, resetting QualitySettings to defaults before each read, and extracting barcode data using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding them, and the QualitySettings property to control reading quality. Developers often need to process batches of images where each read should start with default quality settings to ensure consistent results.
// Prompt: Implement a method that resets all QualitySettings to defaults before processing a new image batch.
// Tags: barcode symbology, generation, recognition, qualitysettings, batch processing, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a batch of Code128 barcode images,
/// resets QualitySettings before each read, and outputs decoded information.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates barcodes, reads them, and cleans up.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Create a unique temporary folder for the batch
        string batchFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(batchFolder);

        // Generate sample barcode images and collect their file paths
        List<string> barcodeFiles = new List<string>();
        for (int i = 0; i < 3; i++)
        {
            string codeText = $"CODE{i + 1}";
            string filePath = Path.Combine(batchFolder, $"barcode{i + 1}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Save each barcode as a PNG image
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            barcodeFiles.Add(filePath);
        }

        // Process the batch, resetting QualitySettings before each read
        foreach (string file in barcodeFiles)
        {
            if (!File.Exists(file))
            {
                Console.WriteLine($"File not found: {file}");
                continue;
            }

            try
            {
                // Specify the expected barcode type for faster decoding
                BaseDecodeType decodeType = DecodeType.Code128;
                using (var reader = new BarCodeReader(file, decodeType))
                {
                    // Reset quality settings to the default preset
                    ResetQualitySettings(reader);

                    // Read all barcodes in the image and output their details
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        Console.WriteLine($"File: {Path.GetFileName(file)} | CodeText: {result.CodeText} | Type: {result.CodeTypeName} | Quality: {result.ReadingQuality}");
                    }
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Failed to read {Path.GetFileName(file)}: {ex.Message}");
            }
        }

        // Clean up temporary folder (optional)
        try
        {
            Directory.Delete(batchFolder, true);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }

    /// <summary>
    /// Resets the reader's QualitySettings to the default NormalQuality preset.
    /// </summary>
    /// <param name="reader">The BarCodeReader instance whose settings are to be reset.</param>
    static void ResetQualitySettings(BarCodeReader reader)
    {
        // Reset to the default preset (NormalQuality)
        reader.QualitySettings = QualitySettings.NormalQuality;
    }
}