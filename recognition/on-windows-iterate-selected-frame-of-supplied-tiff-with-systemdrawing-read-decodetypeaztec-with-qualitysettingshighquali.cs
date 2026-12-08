// Title: Iterate TIFF frames, decode Aztec barcodes, and export results to JSON
// Description: Demonstrates loading a multi‑frame TIFF, selecting each frame, decoding Aztec barcodes using Aspose.BarCode with high‑quality settings, and writing the decoded data together with frame indices to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to work with System.Drawing (or Aspose.Drawing) to process image frames, use BarCodeReader with DecodeType.Aztec, and serialize results. Typical use cases include batch processing of scanned documents, extracting embedded barcodes from multi‑page images, and integrating barcode data into downstream systems. Developers often need to iterate image frames, configure quality settings, and output structured data such as JSON.
// Prompt: On Windows, iterate the selected frame of a supplied TIFF with System.Drawing, read DecodeType.Aztec with QualitySettings.HighQuality, and save decoded results with frame indices to JSON.
// Tags: aztec, barcode, decoding, tiff, frames, json, aspose.barcode, system.drawing

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Provides an example that reads a TIFF file, decodes Aztec barcodes from each frame,
/// and saves the results (including frame indices) to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Represents a decoded barcode result together with the index of the frame it was found in.
    /// </summary>
    class DecodedResult
    {
        public int FrameIndex { get; set; }
        public string CodeTypeName { get; set; }
        public string CodeText { get; set; }
    }

    /// <summary>
    /// Entry point of the application.
    /// Accepts an optional TIFF file path argument, processes each frame,
    /// decodes Aztec barcodes using high‑quality settings, and writes the results to JSON.
    /// </summary>
    /// <param name="args">Command‑line arguments; the first argument may be the TIFF file path.</param>
    static void Main(string[] args)
    {
        // Determine the TIFF file to process (use first argument or fallback to "sample.tiff").
        string tiffPath = args.Length > 0 ? args[0] : "sample.tiff";

        // Verify that the file exists before proceeding.
        if (!File.Exists(tiffPath))
        {
            Console.WriteLine($"File not found: {tiffPath}");
            return;
        }

        // Collection that will hold all decoded results across frames.
        var decodedResults = new List<DecodedResult>();

        // Load the TIFF image using Aspose.Drawing (compatible with System.Drawing API).
        using (Image tiffImage = Image.FromFile(tiffPath))
        {
            // Retrieve the total number of frames (pages) in the TIFF.
            int frameCount = tiffImage.GetFrameCount(FrameDimension.Page);

            // Iterate over each frame.
            for (int i = 0; i < frameCount; i++)
            {
                // Activate the current frame so it can be processed.
                tiffImage.SelectActiveFrame(FrameDimension.Page, i);

                // Convert the active frame to a PNG stream for barcode reading.
                using (var ms = new MemoryStream())
                {
                    tiffImage.Save(ms, ImageFormat.Png);
                    ms.Position = 0; // Reset stream position for reading.

                    // Initialize the barcode reader for Aztec symbology.
                    using (var reader = new BarCodeReader(ms, DecodeType.Aztec))
                    {
                        // Apply high‑quality decoding settings.
                        reader.QualitySettings = QualitySettings.HighQuality;

                        // Perform the barcode detection.
                        BarCodeResult[] results = reader.ReadBarCodes();

                        // Store each detected barcode along with its frame index.
                        foreach (var result in results)
                        {
                            decodedResults.Add(new DecodedResult
                            {
                                FrameIndex = i,
                                CodeTypeName = result.CodeTypeName,
                                CodeText = result.CodeText
                            });
                        }
                    }
                }
            }
        }

        // Serialize the list of results to a formatted JSON string.
        string jsonOutput = JsonSerializer.Serialize(
            decodedResults,
            new JsonSerializerOptions { WriteIndented = true });

        // Write the JSON output to a file.
        string outputPath = "decoded_results.json";
        File.WriteAllText(outputPath, jsonOutput);

        Console.WriteLine($"Decoding completed. Results saved to {outputPath}");
    }
}