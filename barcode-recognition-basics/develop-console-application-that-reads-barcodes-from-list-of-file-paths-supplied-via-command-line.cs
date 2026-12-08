// Title: Read Barcodes from Files Specified via Command Line
// Description: Demonstrates how to read barcodes from image files whose paths are supplied as command‑line arguments, generating sample images when none are provided.
// Category-Description: This example belongs to the Aspose.BarCode reading and generation category. It showcases the use of BarcodeGenerator to create sample barcodes and BarCodeReader to recognize any supported symbology from image files. Typical use cases include batch processing of scanned documents, automated inventory checks, and validation of barcode data in CI pipelines. Developers often need to work with EncodeTypes, DecodeType, BarCodeImageFormat, and BarCodeResult classes to generate and decode barcodes efficiently.
// Prompt: Develop a console application that reads barcodes from a list of file paths supplied via command line.
// Tags: barcode, symbology, read, console, aspose.barcode, generation, recognition

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Console application that reads barcodes from image files supplied via command line.
/// If no arguments are provided, it generates sample barcode images in a temporary folder
/// and then reads them back to demonstrate the workflow.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Array of file paths to be processed. If empty, sample barcodes are generated.</param>
    static void Main(string[] args)
    {
        // Collection of file paths that will be processed
        List<string> filesToRead = new List<string>();
        bool generatedTempFiles = false;
        string tempFolder = string.Empty;

        if (args.Length == 0)
        {
            // No command‑line arguments – generate sample barcode images in a temporary folder
            tempFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempFolder);
            generatedTempFiles = true;

            // Sample data: each entry defines the text, symbology, and output file name
            var sampleData = new[]
            {
                new { Text = "ABC123", Encode = EncodeTypes.Code128, FileName = "code128.png" },
                new { Text = "9876543210", Encode = EncodeTypes.QR, FileName = "qr.png" }
            };

            // Generate each sample barcode and add its path to the processing list
            foreach (var item in sampleData)
            {
                string filePath = Path.Combine(tempFolder, item.FileName);
                using (var generator = new BarcodeGenerator(item.Encode, item.Text))
                {
                    generator.Save(filePath, BarCodeImageFormat.Png);
                }
                filesToRead.Add(filePath);
            }
        }
        else
        {
            // Use the file paths supplied by the user
            filesToRead.AddRange(args);
        }

        // Process each file: attempt to read all supported barcodes
        foreach (string path in filesToRead)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine($"File not found: {path}");
                continue;
            }

            try
            {
                using (var reader = new BarCodeReader(path, DecodeType.AllSupportedTypes))
                {
                    BarCodeResult[] results = reader.ReadBarCodes();

                    if (results.Length == 0)
                    {
                        Console.WriteLine($"No barcodes detected in file: {Path.GetFileName(path)}");
                    }
                    else
                    {
                        // Output each detected barcode's type and decoded text
                        foreach (BarCodeResult result in results)
                        {
                            Console.WriteLine($"{Path.GetFileName(path)}: {result.CodeTypeName} - {result.CodeText}");
                        }
                    }
                }
            }
            catch (ArgumentException ex)
            {
                // Handles cases where the file cannot be loaded as an image
                Console.WriteLine($"Failed to load image '{Path.GetFileName(path)}': {ex.Message}");
            }
            catch (Exception ex)
            {
                // General error handling for unexpected issues
                Console.WriteLine($"Error processing '{Path.GetFileName(path)}': {ex.Message}");
            }
        }

        // Clean up generated temporary files, if any were created
        if (generatedTempFiles && Directory.Exists(tempFolder))
        {
            try
            {
                Directory.Delete(tempFolder, true);
            }
            catch
            {
                // Ignore cleanup errors to avoid terminating the program
            }
        }
    }
}