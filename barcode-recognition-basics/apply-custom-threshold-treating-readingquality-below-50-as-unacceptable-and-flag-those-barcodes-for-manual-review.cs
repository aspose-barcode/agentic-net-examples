// Title: Barcode generation, recognition, and quality threshold evaluation
// Description: This example generates Code128, QR, and DataMatrix barcodes, reads them back, and evaluates the reading quality, flagging scans with quality below 50 for manual review.
// Category-Description: Shows how to use Aspose.BarCode's generation and recognition APIs—BarcodeGenerator, BarCodeReader, and BarCodeResult—to create barcodes, decode them, and assess scan quality. Common in batch processing, inventory systems, and quality‑control pipelines where developers need to detect unreliable reads and trigger manual verification. Suitable for developers searching for end‑to‑end barcode handling patterns in C#.
// Prompt: Apply a custom threshold treating ReadingQuality below 50 as unacceptable and flag those barcodes for manual review.
// Tags: barcode generation, barcode recognition, readingquality, quality threshold, flagging, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates barcode generation, recognition, and quality assessment using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample barcodes, reads them, evaluates reading quality,
    /// and flags any barcode with a quality score below the defined threshold.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for sample barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // List to hold generated file paths
        List<string> barcodeFiles = new List<string>();

        // Generate sample barcodes of different symbologies
        GenerateBarcode(EncodeTypes.Code128, "Sample123", Path.Combine(tempFolder, "code128.png"));
        GenerateBarcode(EncodeTypes.QR, "https://example.com", Path.Combine(tempFolder, "qr.png"));
        GenerateBarcode(EncodeTypes.DataMatrix, "DM12345", Path.Combine(tempFolder, "datamatrix.png"));

        // Add generated file paths to the collection for later processing
        barcodeFiles.Add(Path.Combine(tempFolder, "code128.png"));
        barcodeFiles.Add(Path.Combine(tempFolder, "qr.png"));
        barcodeFiles.Add(Path.Combine(tempFolder, "datamatrix.png"));

        // Process each barcode image: read, display details, and apply quality threshold
        foreach (string filePath in barcodeFiles)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                continue;
            }

            // Initialize a reader that supports all barcode types
            using (var reader = new BarCodeReader(filePath, DecodeType.AllSupportedTypes))
            {
                // Iterate over all detected barcodes in the image
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    double quality = result.ReadingQuality;
                    bool flagForReview = quality < 50.0; // Custom threshold

                    Console.WriteLine($"File: {Path.GetFileName(filePath)}");
                    Console.WriteLine($"  Symbology: {result.CodeTypeName}");
                    Console.WriteLine($"  CodeText: {result.CodeText}");
                    Console.WriteLine($"  ReadingQuality: {quality}");

                    if (flagForReview)
                    {
                        Console.WriteLine("  --> Flagged for manual review (quality below threshold)");
                    }
                }
            }
        }

        // Clean up temporary files and folder
        try
        {
            foreach (string file in barcodeFiles)
            {
                if (File.Exists(file))
                {
                    File.Delete(file);
                }
            }
            Directory.Delete(tempFolder, true);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Cleanup error: {ex.Message}");
        }
    }

    /// <summary>
    /// Generates a barcode image using the specified symbology and text.
    /// </summary>
    /// <param name="encodeType">The barcode symbology to encode.</param>
    /// <param name="codeText">The data to encode in the barcode.</param>
    /// <param name="outputPath">The file path where the image will be saved.</param>
    static void GenerateBarcode(BaseEncodeType encodeType, string codeText, string outputPath)
    {
        using (var generator = new BarcodeGenerator(encodeType, codeText))
        {
            // Optional visual parameters
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;
            generator.Parameters.Resolution = 300f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }
    }
}