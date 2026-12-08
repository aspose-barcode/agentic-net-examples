// Title: Extract PDF417 Structured-Append Sequence Number and Total Count
// Description: Demonstrates generating multi‑segment PDF417 barcodes with structured‑append metadata and reading back the sequence number and total segment count.
// Category-Description: This example belongs to the Aspose.BarCode PDF417 macro (structured‑append) operations collection. It shows how to use BarcodeGenerator to embed macro information (file ID, segment ID, segment count) and BarCodeReader to retrieve that metadata. Developers working with large data sets that need to be split across multiple PDF417 symbols commonly use these APIs to encode and decode segmented barcodes.
// Prompt: Extract PDF417 structured‑append sequence number and total count from multi‑segment PDF417 codes.
// Tags: pdf417, structured-append, barcode-generation, barcode-recognition, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates a set of PDF417 barcode images with structured‑append (macro) information,
/// then reads each image to extract the sequence number and total segment count.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates temporary barcode images, extracts macro data,
    /// and cleans up all generated files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the generated barcode images.
        string tempDir = Path.Combine(Path.GetTempPath(), "Pdf417StructuredAppend_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Sample data for three segments.
        string codeText = "Sample PDF417 Data";
        int totalSegments = 3;
        int fileId = 12345;

        // --------------------------------------------------------------------
        // Generate barcode images for each segment with macro (structured‑append) settings.
        // --------------------------------------------------------------------
        for (int segment = 0; segment < totalSegments; segment++)
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, codeText))
            {
                // Set barcode appearance.
                generator.Parameters.Barcode.XDimension.Pixels = 2;

                // Configure macro (structured‑append) properties.
                generator.Parameters.Barcode.Pdf417.MacroPdf417FileID = fileId;               // Identifier shared by all segments.
                generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentID = segment;          // Zero‑based sequence number.
                generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentsCount = totalSegments; // Total number of segments.

                // Save the generated image.
                string imagePath = Path.Combine(tempDir, $"segment_{segment}.png");
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // --------------------------------------------------------------------
        // Read each barcode image and extract the structured‑append metadata.
        // --------------------------------------------------------------------
        Console.WriteLine("Extracted PDF417 Structured‑Append Metadata:");
        string[] files = Directory.GetFiles(tempDir, "segment_*.png");
        foreach (string file in files)
        {
            if (!File.Exists(file))
                continue;

            using (var reader = new BarCodeReader(file, DecodeType.Pdf417))
            {
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    int sequenceNumber = result.Extended.Pdf417.MacroPdf417SegmentID;
                    int segmentCount = result.Extended.Pdf417.MacroPdf417SegmentsCount;

                    Console.WriteLine($"File: {Path.GetFileName(file)}");
                    Console.WriteLine($"  Sequence Number: {sequenceNumber}");
                    Console.WriteLine($"  Total Segments: {segmentCount}");
                }
            }
        }

        // --------------------------------------------------------------------
        // Cleanup temporary files and directory.
        // --------------------------------------------------------------------
        foreach (string file in files)
        {
            try { File.Delete(file); } catch { }
        }
        try { Directory.Delete(tempDir); } catch { }
    }
}