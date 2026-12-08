// Title: Barcode Confidence Reader Console Utility
// Description: Demonstrates generating sample barcodes, reading them with checksum validation, and printing each barcode's confidence level.
// Category-Description: This example belongs to the Aspose.BarCode reading and validation category, showcasing how to use BarCodeGenerator to create barcodes, BarCodeReader with ChecksumValidation.Default to decode them, and retrieve confidence scores. Developers often need to verify barcode quality and integrity in batch processing scenarios, making use of EncodeTypes, DecodeType, and BarCodeResult classes.
// Prompt: Create a console utility that accepts a directory path, applies ChecksumValidation.Default, and outputs each barcode's confidence level.
// Tags: barcode, confidence, checksumvalidation, console, aspose.barcode, generation, recognition

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Console utility that generates sample barcodes, reads them with checksum validation,
/// and outputs each barcode's confidence level. If no directory is supplied, a temporary
/// folder is created and cleaned up after processing.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional directory path argument, generates sample barcodes,
    /// reads them using <see cref="BarCodeReader"/> with <see cref="ChecksumValidation.Default"/>,
    /// and writes the confidence level of each detected barcode to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments; the first argument may be a directory path.</param>
    static void Main(string[] args)
    {
        string directoryPath;
        bool isTempFolder = false;

        // Determine target directory: use argument if provided and valid, otherwise create a temporary folder.
        if (args.Length > 0 && !string.IsNullOrWhiteSpace(args[0]))
        {
            directoryPath = args[0];
            if (!Directory.Exists(directoryPath))
            {
                Console.WriteLine($"Directory does not exist: {directoryPath}");
                return;
            }
        }
        else
        {
            directoryPath = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directoryPath);
            isTempFolder = true;
        }

        // List to keep track of generated barcode image file paths.
        var generatedFiles = new List<string>();

        // ---- Generate sample Code128 barcode ----
        string code128Path = Path.Combine(directoryPath, "sample_code128.png");
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Save(code128Path, BarCodeImageFormat.Png);
        }
        generatedFiles.Add(code128Path);

        // ---- Generate sample QR barcode ----
        string qrPath = Path.Combine(directoryPath, "sample_qr.png");
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "QRsample"))
        {
            generator.Save(qrPath, BarCodeImageFormat.Png);
        }
        generatedFiles.Add(qrPath);

        // ---- Process each generated barcode image ----
        foreach (string filePath in generatedFiles)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                continue;
            }

            try
            {
                // Initialize reader for all supported barcode types.
                using (BarCodeReader reader = new BarCodeReader(filePath, DecodeType.AllSupportedTypes))
                {
                    // Apply default checksum validation.
                    reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;

                    // Read all barcodes in the image and output their confidence levels.
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        Console.WriteLine($"{Path.GetFileName(filePath)} - Type: {result.CodeTypeName} - Confidence: {result.Confidence}");
                    }
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Failed to read '{filePath}': {ex.Message}");
            }
        }

        // ---- Cleanup temporary folder if it was created by this program ----
        if (isTempFolder)
        {
            try
            {
                Directory.Delete(directoryPath, true);
            }
            catch
            {
                // Suppress any cleanup errors to avoid breaking the utility.
            }
        }
    }
}