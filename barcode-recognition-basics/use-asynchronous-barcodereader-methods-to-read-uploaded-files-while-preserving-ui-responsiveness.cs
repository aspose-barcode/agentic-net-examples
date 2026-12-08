// Title: Asynchronous Barcode Reading from Uploaded Files
// Description: Demonstrates how to generate sample barcode images, then read them asynchronously using Aspose.BarCode's BarCodeReader to keep the UI responsive.
// Category-Description: This example belongs to the Aspose.BarCode reading category, showcasing asynchronous barcode recognition with BarCodeReader. It covers generating barcodes, using DecodeType.AllSupportedTypes, and processing results without blocking the main thread—common tasks for desktop or web applications that need responsive UI while handling multiple image files.
// Prompt: Use asynchronous BarCodeReader methods to read uploaded files while preserving UI responsiveness.
// Tags: barcode, asynchronous, read, decode, aspose.barcode, barcodereader, ui-responsiveness

using System;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates asynchronous barcode generation and reading using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample barcodes, reads them asynchronously, and cleans up temporary files.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static async Task Main(string[] args)
    {
        // Create a dedicated temporary folder for generated barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define sample barcodes to generate (type, text, file name)
        var samples = new List<(BaseEncodeType encodeType, string codeText, string fileName)>
        {
            (EncodeTypes.Code128, "ABC123", "code128.png"),
            (EncodeTypes.QR, "https://example.com", "qr.png"),
            (EncodeTypes.DataMatrix, "DM12345", "datamatrix.png")
        };

        var generatedFiles = new List<string>();

        // Generate barcode images and store their file paths
        foreach (var sample in samples)
        {
            string filePath = Path.Combine(tempFolder, sample.fileName);
            using (var generator = new BarcodeGenerator(sample.encodeType, sample.codeText))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            generatedFiles.Add(filePath);
        }

        // Prepare asynchronous read tasks for each generated file
        var readTasks = new List<Task>();
        foreach (string file in generatedFiles)
        {
            if (!File.Exists(file))
            {
                Console.WriteLine($"File not found: {file}");
                continue;
            }

            // Queue asynchronous barcode reading
            readTasks.Add(ReadBarcodeAsync(file, DecodeType.AllSupportedTypes));
        }

        // Await completion of all read operations
        await Task.WhenAll(readTasks);

        // Clean up temporary folder (ignore any errors during deletion)
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Suppress cleanup exceptions
        }
    }

    /// <summary>
    /// Reads barcodes from an image file asynchronously using BarCodeReader.
    /// </summary>
    /// <param name="imagePath">Full path to the barcode image.</param>
    /// <param name="decodeType">Decode type specifying which symbologies to recognize.</param>
    private static async Task ReadBarcodeAsync(string imagePath, BaseDecodeType decodeType)
    {
        await Task.Run(() =>
        {
            try
            {
                // Initialize reader for the given image and decode type
                using (var reader = new BarCodeReader(imagePath, decodeType))
                {
                    // Perform synchronous read inside the background task
                    BarCodeResult[] results = reader.ReadBarCodes();
                    foreach (var result in results)
                    {
                        Console.WriteLine($"File: {Path.GetFileName(imagePath)} | Type: {result.CodeTypeName} | Text: {result.CodeText}");
                    }
                }
            }
            catch (ArgumentException ex) when (ex.Message.Contains("Image loading failed"))
            {
                // Handle cases where the image cannot be loaded (e.g., corrupted file)
                Console.WriteLine($"Skipping unreadable file: {imagePath}");
            }
            catch (Exception ex)
            {
                // Log any other unexpected errors during reading
                Console.WriteLine($"Error reading {imagePath}: {ex.Message}");
            }
        });
    }
}