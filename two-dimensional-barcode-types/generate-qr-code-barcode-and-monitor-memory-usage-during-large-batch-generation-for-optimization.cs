// Title: Generate QR Code Batch and Monitor Memory Usage
// Description: Demonstrates generating multiple QR Code barcodes using Aspose.BarCode and tracking the process memory consumption after each generation.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on batch creation of QR Code symbols and runtime memory profiling. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce PNG images, while leveraging System.Diagnostics.Process to monitor private memory size. Developers often need such patterns for performance tuning, large‑scale barcode production, and resource‑aware applications.
// Prompt: Generate QR Code barcode and monitor memory usage during large batch generation for optimization.
// Tags: qr code, barcode generation, memory monitoring, batch processing, aspose.barcode, png output

using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a batch of QR Code images and reports memory usage after each generation.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates QR Code barcodes, saves them as PNG files, and logs memory consumption.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Create a unique temporary folder for the batch output
        string outputDir = Path.Combine(Path.GetTempPath(), "QrBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        int batchSize = 10; // Sample size for demonstration; adjust as needed for larger batches
        List<string> generatedFiles = new List<string>();
        Process currentProcess = Process.GetCurrentProcess();

        // Loop to generate each QR Code image
        for (int i = 0; i < batchSize; i++)
        {
            // Prepare the text to encode and the target file path
            string codeText = $"Sample QR {i + 1}";
            string filePath = Path.Combine(outputDir, $"qr_{i + 1}.png");

            // Configure and generate the QR Code using Aspose.BarCode
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4f;               // Set module size
                generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM; // Set error correction level
                generator.Save(filePath, BarCodeImageFormat.Png);                 // Save as PNG
            }

            // Record the generated file and current memory usage
            generatedFiles.Add(filePath);
            long memoryBytes = currentProcess.PrivateMemorySize64;
            Console.WriteLine($"Generated: {filePath} | Memory Usage: {memoryBytes / (1024 * 1024)} MB");
        }

        // Final summary output
        Console.WriteLine($"Batch generation completed. Files saved to: {outputDir}");
    }
}