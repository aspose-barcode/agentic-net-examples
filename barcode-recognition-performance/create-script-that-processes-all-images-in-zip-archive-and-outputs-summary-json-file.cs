// Title: Process images in ZIP and generate barcode summary JSON
// Description: This example extracts image files from a ZIP archive, scans each image for barcodes using Aspose.BarCode, and writes a JSON summary of detected barcodes per image.
// Category-Description: Demonstrates batch barcode recognition in Aspose.BarCode. It shows how to work with ZipArchive, read image streams, use BarCodeReader with DecodeType.AllSupportedTypes, and serialize results to JSON. Typical use cases include inventory processing, document scanning, or any scenario where multiple images need to be analyzed for barcodes. Developers often need to iterate over archives, handle various image formats, and produce structured output for downstream systems.
// Prompt: Create a script that processes all images in a zip archive and outputs a summary JSON file.
// Tags: barcode, batch-processing, zip, json, aspose.barcode, barcode-recognition, image-processing

using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Entry point for the barcode batch processing example.
/// </summary>
class Program
{
    /// <summary>
    /// Scans all supported image files inside a ZIP archive for barcodes and writes a JSON summary.
    /// </summary>
    /// <param name="args">Optional command‑line argument specifying the path to the ZIP file.</param>
    static void Main(string[] args)
    {
        // Determine the ZIP file path (use first argument or default to "sample.zip").
        string zipPath = args.Length > 0 ? args[0] : "sample.zip";

        // Verify that the ZIP file exists before proceeding.
        if (!File.Exists(zipPath))
        {
            Console.WriteLine($"Zip file not found: {zipPath}");
            return;
        }

        // Prepare a container for the final summary data.
        var summary = new Summary();

        // Open the ZIP archive for reading.
        using (FileStream zipStream = new FileStream(zipPath, FileMode.Open, FileAccess.Read))
        using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Read))
        {
            // Iterate over each entry in the archive.
            foreach (ZipArchiveEntry entry in archive.Entries)
            {
                // Skip directories or empty entries.
                if (entry.Length == 0)
                    continue;

                // Filter by supported image extensions.
                string ext = Path.GetExtension(entry.FullName).ToLowerInvariant();
                if (ext != ".png" && ext != ".jpg" && ext != ".jpeg" && ext != ".bmp" && ext != ".gif" && ext != ".tif" && ext != ".tiff")
                    continue;

                // Create a result holder for the current image.
                var imageResult = new ImageResult { FileName = entry.FullName };

                // Extract the image data into a memory stream.
                using (Stream entryStream = entry.Open())
                using (MemoryStream ms = new MemoryStream())
                {
                    entryStream.CopyTo(ms);
                    ms.Position = 0;

                    try
                    {
                        // Initialize the barcode reader for all supported types.
                        using (BarCodeReader reader = new BarCodeReader(ms, DecodeType.AllSupportedTypes))
                        {
                            // Read all barcodes found in the image.
                            BarCodeResult[] results = reader.ReadBarCodes();
                            if (results != null)
                            {
                                foreach (BarCodeResult result in results)
                                {
                                    // Capture barcode details.
                                    var info = new BarcodeInfo
                                    {
                                        Type = result.CodeTypeName,
                                        Text = result.CodeText,
                                        ReadingQuality = result.ReadingQuality
                                    };
                                    imageResult.Barcodes.Add(info);
                                }
                            }
                        }
                    }
                    catch (ArgumentException)
                    {
                        // Image loading failed (e.g., corrupted file); skip this entry.
                        Console.WriteLine($"Skipping unsupported image: {entry.FullName}");
                    }
                }

                // Add the processed image result to the summary.
                summary.Images.Add(imageResult);
            }
        }

        // Serialize the summary object to formatted JSON.
        string json = JsonSerializer.Serialize(summary, new JsonSerializerOptions { WriteIndented = true });

        // Write the JSON output to a file.
        string outputPath = "summary.json";
        File.WriteAllText(outputPath, json);
        Console.WriteLine($"Summary written to {outputPath}");
    }
}

/// <summary>
/// Represents the overall summary containing results for each processed image.
/// </summary>
class Summary
{
    public List<ImageResult> Images { get; set; } = new List<ImageResult>();
}

/// <summary>
/// Holds barcode detection results for a single image file.
/// </summary>
class ImageResult
{
    public string FileName { get; set; }
    public List<BarcodeInfo> Barcodes { get; set; } = new List<BarcodeInfo>();
}

/// <summary>
/// Details of an individual barcode detected within an image.
/// </summary>
class BarcodeInfo
{
    public string Type { get; set; }
    public string Text { get; set; }
    public double ReadingQuality { get; set; }
}