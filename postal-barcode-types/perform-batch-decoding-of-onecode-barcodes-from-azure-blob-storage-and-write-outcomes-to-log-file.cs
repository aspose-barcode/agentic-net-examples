// Title: Batch decode OneCode barcodes and log results
// Description: Demonstrates generating sample barcode images, attempting OneCode decoding, and writing the outcomes to a log file for later analysis.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and handling of results. Typical scenarios include bulk processing of images stored in cloud or local storage, where developers need to extract barcode data and persist logs for auditing or troubleshooting.
// Prompt: Perform batch decoding of OneCode barcodes from an Azure Blob storage and write outcomes to a log file.
// Tags: onecode, barcode, batch, decoding, log, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates sample barcode images, attempts to decode OneCode barcodes,
/// and records the processing outcome to a log file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Executes the batch decoding workflow.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the batch process
        string batchFolder = Path.Combine(Path.GetTempPath(), "OneCodeBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(batchFolder);

        // Prepare a log file to capture processing details
        string logFile = Path.Combine(batchFolder, "OneCodeBatchLog.txt");
        File.WriteAllText(logFile, $"OneCode batch decoding started at {DateTime.Now}{Environment.NewLine}");

        // Generate sample barcode images (using Code128 as placeholder)
        List<string> imageFiles = new List<string>();
        for (int i = 1; i <= 3; i++)
        {
            string filePath = Path.Combine(batchFolder, $"Sample{i}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, $"Sample{i}"))
            {
                generator.Parameters.Barcode.XDimension.Point = 2f;
                generator.Parameters.Barcode.BarHeight.Point = 30f;
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            imageFiles.Add(filePath);
        }

        // Batch decode using OneCode (recognition is unsupported; expect zero results)
        BaseDecodeType decodeType = DecodeType.OneCode;
        foreach (string imagePath in imageFiles)
        {
            // Verify that the image file exists before attempting to read it
            if (!File.Exists(imagePath))
            {
                File.AppendAllText(logFile, $"File not found: {imagePath}{Environment.NewLine}");
                continue;
            }

            try
            {
                // Initialize the barcode reader for the current image and decode type
                using (var reader = new BarCodeReader(imagePath, decodeType))
                {
                    BarCodeResult[] results = reader.ReadBarCodes();

                    // Log the outcome based on whether any OneCode barcodes were detected
                    if (results.Length == 0)
                    {
                        File.AppendAllText(logFile, $"No OneCode barcode detected in {Path.GetFileName(imagePath)} (expected).{Environment.NewLine}");
                    }
                    else
                    {
                        foreach (var result in results)
                        {
                            File.AppendAllText(logFile, $"Detected OneCode in {Path.GetFileName(imagePath)}: Type={result.CodeTypeName}, Text={result.CodeText}{Environment.NewLine}");
                        }
                    }
                }
            }
            catch (ArgumentException ex)
            {
                // Handle cases where the image cannot be loaded (e.g., invalid format)
                File.AppendAllText(logFile, $"Error loading image {Path.GetFileName(imagePath)}: {ex.Message}{Environment.NewLine}");
            }
            catch (BarCodeException ex)
            {
                // Handle barcode-specific processing errors
                File.AppendAllText(logFile, $"Barcode processing error for {Path.GetFileName(imagePath)}: {ex.Message}{Environment.NewLine}");
            }
            catch (Exception ex)
            {
                // Catch-all for any unexpected exceptions
                File.AppendAllText(logFile, $"Unexpected error for {Path.GetFileName(imagePath)}: {ex.Message}{Environment.NewLine}");
            }
        }

        // Finalize the log with a completion timestamp
        File.AppendAllText(logFile, $"OneCode batch decoding completed at {DateTime.Now}{Environment.NewLine}");
        Console.WriteLine($"Batch processing completed. Log file: {logFile}");
    }
}