// Title: Barcode generation, decoding and logging demo
// Description: This example creates several barcode images, saves them, then reads each image to decode the barcode while logging attempts, successes, and failures with timestamps and file paths.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition APIs, using BarcodeGenerator to create barcodes and BarCodeReader to decode them. Typical scenarios include producing barcodes for inventory, shipping, or tickets and verifying them programmatically. Developers often need to log processing details such as timestamps, file locations, and decoding results, which this example illustrates.
// Prompt: Implement logging of barcode decoding attempts, successes, and failures with timestamps and source file paths.
// Tags: barcode generation, barcode recognition, logging, code128, qr, datamatrix, pdf417, aspose.barcode, c#

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating barcodes, saving them, decoding them, and logging the process.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample barcodes, decodes them, and logs each step.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for generated images and log file
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeLogDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the log file path within the temporary folder
        string logFile = Path.Combine(tempFolder, "barcode_log.txt");

        // Local helper method to write timestamped log entries to console and file
        void Log(string message)
        {
            string line = $"{DateTime.Now:O} {message}";
            Console.WriteLine(line);
            File.AppendAllText(logFile, line + Environment.NewLine);
        }

        // Define sample barcodes to generate: symbology, text, and output file name
        var samples = new List<(BaseEncodeType encodeType, string text, string fileName)>
        {
            (EncodeTypes.Code128, "CODE128_SAMPLE", "code128.png"),
            (EncodeTypes.QR, "QR_SAMPLE_TEXT", "qr.png"),
            (EncodeTypes.DataMatrix, "DM_SAMPLE", "datamatrix.png"),
            (EncodeTypes.Pdf417, "PDF417_SAMPLE", "pdf417.png")
        };

        // Keep track of generated file paths for later decoding
        var generatedFiles = new List<string>();

        // -----------------------------------------------------------------
        // Generate barcode images and log each creation
        // -----------------------------------------------------------------
        foreach (var (encodeType, text, fileName) in samples)
        {
            string filePath = Path.Combine(tempFolder, fileName);
            using (BarcodeGenerator generator = new BarcodeGenerator(encodeType, text))
            {
                // Set minimal visual parameters (optional)
                generator.Parameters.Barcode.XDimension.Pixels = 2f;
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            generatedFiles.Add(filePath);
            Log($"Generated barcode: {filePath}");
        }

        // -----------------------------------------------------------------
        // Decode each generated barcode image and log attempts/results
        // -----------------------------------------------------------------
        foreach (string filePath in generatedFiles)
        {
            Log($"Decoding attempt for file: {filePath}");

            if (!File.Exists(filePath))
            {
                Log($"File not found: {filePath}");
                continue;
            }

            try
            {
                using (BarCodeReader reader = new BarCodeReader(filePath, DecodeType.AllSupportedTypes))
                {
                    BarCodeResult[] results = reader.ReadBarCodes();

                    // Check for successful detection and non‑empty text
                    if (results != null && results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText))
                    {
                        foreach (BarCodeResult result in results)
                        {
                            Log($"SUCCESS - Type: {result.CodeTypeName}, Text: {result.CodeText}");
                        }
                    }
                    else
                    {
                        Log("FAILURE - No barcode detected or empty CodeText.");
                    }
                }
            }
            catch (ArgumentException ex)
            {
                // Handles cases where the image cannot be loaded or is invalid
                Log($"FAILURE - Image loading failed: {ex.Message}");
            }
            catch (Exception ex)
            {
                // Catch‑all for any unexpected errors during decoding
                Log($"FAILURE - Unexpected error: {ex.Message}");
            }
        }

        // Final log entry indicating completion of the process
        Log("Processing completed.");
    }
}