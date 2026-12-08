// Title: Code128 Barcode Generation and Recognition with XDimension = 2 Pixels at Multiple Resolutions
// Description: Demonstrates generating Code128 barcodes with a 2‑pixel X‑dimension and recognizing them across different image DPI settings.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to create barcodes, configuring XDimension and image resolution, and BarCodeReader to decode them. Typical scenarios include testing barcode quality at various DPI levels, validating scanner compatibility, and automating barcode verification workflows. Developers often work with EncodeTypes, DecodeType, BarCodeImageFormat, and related parameter classes for fine‑tuned barcode handling.
// Prompt: Test recognition of Code128 barcodes with XDimension set to 2 pixels across multiple image resolutions.
// Tags: code128, barcode, generation, recognition, xdimension, resolution, png, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates Code128 barcodes with a specific X‑dimension,
/// saves them at various resolutions, and then reads them back using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates temporary PNG files containing Code128 barcodes,
    /// each rendered at a different DPI, then reads and prints the decoded values.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for generated images
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define image resolutions (DPI) to test
        float[] resolutions = new float[] { 72f, 150f, 300f };
        List<string> generatedFiles = new List<string>();

        // Generate Code128 barcodes with XDimension = 2 pixels at each resolution
        foreach (float res in resolutions)
        {
            string filePath = Path.Combine(tempFolder, $"code128_{res}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Test123"))
            {
                // Set the narrow bar width (X‑dimension) to 2 pixels
                generator.Parameters.Barcode.XDimension.Pixels = 2f;
                // Apply the current DPI setting
                generator.Parameters.Resolution = res;
                // Save the barcode image as PNG
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            generatedFiles.Add(filePath);
        }

        // Recognize each generated barcode file
        foreach (string file in generatedFiles)
        {
            if (!File.Exists(file))
            {
                Console.WriteLine($"File not found: {file}");
                continue;
            }

            using (var reader = new BarCodeReader(file, DecodeType.Code128))
            {
                // Read all barcodes in the image (default quality settings)
                BarCodeResult[] results = reader.ReadBarCodes();
                Console.WriteLine($"File: {Path.GetFileName(file)} - Barcodes read: {results.Length}");
                foreach (BarCodeResult result in results)
                {
                    Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                }
            }
        }

        // Optional cleanup: delete the temporary folder and its contents
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore any cleanup errors (e.g., files in use)
        }
    }
}