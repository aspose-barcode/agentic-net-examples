// Title: Iterate TIFF frames, decode PDF417 barcodes, and export results to JSON
// Description: The example loads a multi-page TIFF, extracts each frame, decodes PDF417 barcodes using Aspose.BarCode, and writes the decoded texts together with frame indices to a JSON file.
// Category-Description: This sample belongs to the Aspose.BarCode barcode recognition category, demonstrating how to work with image frames, configure high-performance decoding, and serialize results. It showcases the BarCodeReader, QualitySettings, and System.Drawing image handling classes, which developers commonly use for batch barcode extraction from multi-page documents.
// Prompt: On Windows, iterate the selected frame of a supplied TIFF with System.Drawing, read DecodeType.Pdf417 with QualitySettings.HighPerformance, and save decoded results with frame indices to JSON.
// Tags: pdf417, barcode recognition, tiff, frame iteration, json output, aspose.barcode, system.drawing, highperformance

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates iterating TIFF frames, decoding PDF417 barcodes, and saving results to JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Processes a TIFF file, decodes barcodes per frame, and writes JSON output.
    /// </summary>
    /// <param name="args">Command-line arguments; first argument is optional path to the TIFF file.</param>
    static void Main(string[] args)
    {
        // Determine the TIFF file path (use first argument or fallback to "sample.tif")
        string tiffPath = args.Length > 0 ? args[0] : "sample.tif";

        // Verify that the file exists before proceeding
        if (!File.Exists(tiffPath))
        {
            Console.WriteLine($"File not found: {tiffPath}");
            return;
        }

        // Collection to hold decoding results for each frame
        var records = new List<FrameRecord>();

        // Load the TIFF image using System.Drawing (Aspose.Drawing)
        using (Image tiffImage = Image.FromFile(tiffPath))
        {
            // Get the total number of frames/pages in the TIFF
            int frameCount = tiffImage.GetFrameCount(FrameDimension.Page);

            // Iterate over each frame
            for (int i = 0; i < frameCount; i++)
            {
                // Select the current frame as the active image
                tiffImage.SelectActiveFrame(FrameDimension.Page, i);

                // Convert the selected frame to a PNG stream for barcode reading
                using (var ms = new MemoryStream())
                {
                    tiffImage.Save(ms, ImageFormat.Png);
                    ms.Position = 0; // Reset stream position for reading

                    // Initialize the barcode reader for PDF417 symbology
                    using (var reader = new BarCodeReader(ms, DecodeType.Pdf417))
                    {
                        // Use high‑performance quality settings
                        reader.QualitySettings = QualitySettings.HighPerformance;

                        // Perform barcode detection on the current frame
                        var results = reader.ReadBarCodes();

                        // Collect non‑empty barcode texts
                        var barcodes = new List<string>();
                        foreach (var result in results)
                        {
                            if (!string.IsNullOrEmpty(result.CodeText))
                                barcodes.Add(result.CodeText);
                        }

                        // Store the results with the corresponding frame index
                        records.Add(new FrameRecord
                        {
                            FrameIndex = i,
                            Barcodes = barcodes
                        });
                    }
                }
            }
        }

        // Serialize the collected records to a formatted JSON string
        string json = JsonSerializer.Serialize(records, new JsonSerializerOptions { WriteIndented = true });

        // Determine output path (same directory as the source TIFF)
        string outputPath = Path.Combine(Path.GetDirectoryName(tiffPath) ?? "", "decoded_results.json");

        // Write JSON to file
        File.WriteAllText(outputPath, json);
        Console.WriteLine($"Decoded results saved to: {outputPath}");
    }

    // Simple DTO to hold barcode data per frame
    class FrameRecord
    {
        public int FrameIndex { get; set; }
        public List<string> Barcodes { get; set; }
    }
}