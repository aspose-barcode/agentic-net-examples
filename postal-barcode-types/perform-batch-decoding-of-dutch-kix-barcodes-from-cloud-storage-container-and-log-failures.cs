// Title: Batch decode Dutch KIX barcodes and log failures
// Description: Demonstrates generating a set of Dutch KIX barcode images, decoding them in batch, and recording any failures to a log file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows how to use BarcodeGenerator to create barcodes, BarCodeReader to decode them, and typical file handling for batch processing. Developers working with bulk barcode operations, such as inventory or shipping systems, often need to generate test data, decode multiple images, and capture errors for troubleshooting.
// Prompt: Perform batch decoding of Dutch KIX barcodes from a cloud storage container and log failures.
// Tags: dutch kix, barcode generation, barcode recognition, batch processing, error logging, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates Dutch KIX barcode images, decodes them in batch,
/// and logs any decoding failures to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Performs the batch generation, decoding, and logging.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the batch processing
        string batchFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(batchFolder);

        // Sample data that will be encoded into Dutch KIX barcodes
        List<string> sampleTexts = new List<string>
        {
            "123456ASPOSE",
            "ABCDEF",
            "9876543210",
            "KIXTEST",
            "POST123"
        };

        // Generate barcode images from the sample data
        List<string> barcodeFiles = new List<string>();
        foreach (string text in sampleTexts)
        {
            string filePath = Path.Combine(batchFolder, $"{text}.png");
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DutchKIX, text))
            {
                // Configure barcode appearance
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Parameters.Barcode.BarHeight.Pixels = 50;
                // Save the generated barcode as a PNG file
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            barcodeFiles.Add(filePath);
        }

        // Prepare a log file to capture any decoding failures
        string logPath = Path.Combine(batchFolder, "failures.log");
        if (File.Exists(logPath))
            File.Delete(logPath);

        // Set the decode type to Dutch KIX
        BaseDecodeType decodeType = DecodeType.DutchKIX;

        // Decode each generated barcode image
        foreach (string file in barcodeFiles)
        {
            try
            {
                using (BarCodeReader reader = new BarCodeReader(file, decodeType))
                {
                    BarCodeResult[] results = reader.ReadBarCodes();
                    if (results.Length > 0)
                    {
                        // Output successful decoding results to the console
                        foreach (BarCodeResult result in results)
                        {
                            Console.WriteLine($"File: {Path.GetFileName(file)} | Type: {result.CodeTypeName} | Text: {result.CodeText}");
                        }
                    }
                    else
                    {
                        // No barcode detected – log the failure
                        string msg = $"No barcode detected in file: {file}";
                        Console.WriteLine(msg);
                        File.AppendAllText(logPath, msg + Environment.NewLine);
                    }
                }
            }
            catch (ArgumentException ex)
            {
                // Handle image loading errors and log them
                string msg = $"Failed to load image '{file}': {ex.Message}";
                Console.WriteLine(msg);
                File.AppendAllText(logPath, msg + Environment.NewLine);
            }
            catch (Exception ex)
            {
                // Handle any other processing errors and log them
                string msg = $"Error processing file '{file}': {ex.Message}";
                Console.WriteLine(msg);
                File.AppendAllText(logPath, msg + Environment.NewLine);
            }
        }

        // Indicate completion and location of the failure log
        Console.WriteLine($"Batch processing completed. Failures logged to: {logPath}");
    }
}