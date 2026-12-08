// Title: Batch barcode generation and reading with confidence metrics
// Description: Demonstrates generating multiple barcode images, storing them in a temporary folder, and reading each image to capture confidence and reading quality values.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader for decoding them, covering common scenarios such as batch processing, quality assessment, and handling multiple symbologies. Developers often need to generate test data, validate scanning performance, or extract confidence metrics from scanned images, making this pattern a frequent requirement in inventory, logistics, and retail applications.
// Prompt: Batch read multiple barcode images from a network share, capturing Confidence and ReadingQuality for each file.
// Tags: barcode, batch, confidence, readingquality, generation, recognition, aspose.barcode, code128, qr, datamatrix, png

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates batch generation of barcode images and reading them back to obtain confidence and reading quality metrics.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates sample barcodes, reads them, and outputs detection details.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Create a dedicated temporary folder for the batch operation
        string batchFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(batchFolder);

        // List to hold generated barcode file paths
        var barcodeFiles = new List<string>();

        // Generate sample barcode images of different symbologies
        GenerateBarcode(barcodeFiles, batchFolder, EncodeTypes.Code128, "CODE128_SAMPLE", BarCodeImageFormat.Png);
        GenerateBarcode(barcodeFiles, batchFolder, EncodeTypes.QR, "QR_SAMPLE", BarCodeImageFormat.Png);
        GenerateBarcode(barcodeFiles, batchFolder, EncodeTypes.DataMatrix, "DM_SAMPLE", BarCodeImageFormat.Png);

        // Iterate over each generated file and read barcode data, capturing confidence metrics
        foreach (string filePath in barcodeFiles)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                continue;
            }

            try
            {
                // Initialize the reader for all supported barcode types
                using (var reader = new BarCodeReader(filePath, DecodeType.AllSupportedTypes))
                {
                    // Process each detected barcode in the image
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        Console.WriteLine($"File: {Path.GetFileName(filePath)}");
                        Console.WriteLine($"  CodeType: {result.CodeTypeName}");
                        Console.WriteLine($"  CodeText: {result.CodeText}");
                        Console.WriteLine($"  Confidence: {result.Confidence}");
                        Console.WriteLine($"  ReadingQuality: {result.ReadingQuality}");
                    }
                }
            }
            catch (ArgumentException ex)
            {
                // Handle cases where the file cannot be processed as a barcode image
                Console.WriteLine($"Failed to read '{filePath}': {ex.Message}");
            }
        }

        // Clean up the temporary folder and its contents
        try
        {
            Directory.Delete(batchFolder, true);
        }
        catch
        {
            // Suppress any exceptions during cleanup to avoid interrupting the flow
        }
    }

    /// <summary>
    /// Generates a barcode image using the specified parameters and adds its path to the provided list.
    /// </summary>
    /// <param name="fileList">Collection that will receive the generated file path.</param>
    /// <param name="folder">Destination folder for the image file.</param>
    /// <param name="encodeType">Symbology to encode.</param>
    /// <param name="codeText">Text to encode in the barcode.</param>
    /// <param name="imageFormat">Image format for the saved file.</param>
    static void GenerateBarcode(List<string> fileList, string folder, BaseEncodeType encodeType, string codeText, BarCodeImageFormat imageFormat)
    {
        // Determine file extension based on the image format
        string extension = imageFormat.ToString().ToLower();
        string filePath = Path.Combine(folder, $"{codeText}.{extension}");

        // Create the barcode and save it to disk
        using (var generator = new BarcodeGenerator(encodeType, codeText))
        {
            generator.Save(filePath, imageFormat);
        }

        // Record the generated file path for later processing
        fileList.Add(filePath);
    }
}