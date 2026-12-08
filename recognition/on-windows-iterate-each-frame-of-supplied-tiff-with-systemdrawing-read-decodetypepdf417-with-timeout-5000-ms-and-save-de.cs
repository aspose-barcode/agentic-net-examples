// Title: Decode PDF417 barcodes from each frame of a TIFF and export results to JSON
// Description: Demonstrates how to iterate through TIFF frames using System.Drawing, decode PDF417 barcodes with a 5‑second timeout, and write the decoded texts together with frame indices to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showing how to use BarCodeReader with DecodeType.Pdf417 on image streams. Typical use cases include processing multi‑page documents (e.g., TIFF) to extract embedded PDF417 barcodes for inventory, shipping, or ID scanning. Developers often need to handle per‑frame processing, set recognition timeouts, and serialize results for downstream systems.
// Prompt: On Windows, iterate each frame of a supplied TIFF with System.Drawing, read DecodeType.Pdf417 with Timeout=5000 ms, and save decoded results with frame indices to JSON.
// Tags: pdf417, barcode, recognition, tiff, multiframe, json, aspose.barcode, system.drawing

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Contains the entry point for the barcode extraction example.
/// </summary>
class Program
{
    /// <summary>
    /// Simple DTO to hold barcode texts for a specific TIFF frame.
    /// </summary>
    class FrameResult
    {
        public int Frame { get; set; }
        public List<string> Barcodes { get; set; }
    }

    /// <summary>
    /// Processes a TIFF file, decodes PDF417 barcodes from each frame, and writes results to a JSON file.
    /// </summary>
    /// <param name="args">Optional command‑line argument specifying the path to the TIFF file.</param>
    static void Main(string[] args)
    {
        // Determine the TIFF file path: use first argument or fallback to "sample.tiff".
        string tiffPath = args.Length > 0 ? args[0] : "sample.tiff";

        // Verify that the file exists before proceeding.
        if (!File.Exists(tiffPath))
        {
            Console.WriteLine($"File not found: {tiffPath}");
            return;
        }

        // Collect results for all frames.
        var allResults = new List<FrameResult>();

        // Load the multi‑page TIFF using System.Drawing (Aspose.Drawing).
        using (Image tiffImage = Image.FromFile(tiffPath))
        {
            // Get the total number of frames (pages) in the TIFF.
            int frameCount = tiffImage.GetFrameCount(FrameDimension.Page);

            // Iterate over each frame.
            for (int i = 0; i < frameCount; i++)
            {
                // Activate the current frame for processing.
                tiffImage.SelectActiveFrame(FrameDimension.Page, i);

                // Convert the active frame to a PNG stream for barcode reading.
                using (MemoryStream ms = new MemoryStream())
                {
                    tiffImage.Save(ms, ImageFormat.Png);
                    ms.Position = 0; // Reset stream position.

                    // Initialize the barcode reader for PDF417 symbology.
                    using (BarCodeReader reader = new BarCodeReader(ms, DecodeType.Pdf417))
                    {
                        // Set a 5‑second timeout for recognition.
                        reader.Timeout = 5000;
                        var barcodes = new List<string>();

                        try
                        {
                            // Perform barcode detection on the current frame.
                            BarCodeResult[] results = reader.ReadBarCodes();
                            foreach (BarCodeResult result in results)
                            {
                                barcodes.Add(result.CodeText);
                            }
                        }
                        catch (RecognitionAbortedException ex)
                        {
                            // Log timeout occurrences without halting the whole process.
                            Console.WriteLine($"Timeout on frame {i}: {ex.Message}");
                        }

                        // Store the results for this frame.
                        allResults.Add(new FrameResult
                        {
                            Frame = i,
                            Barcodes = barcodes
                        });
                    }
                }
            }
        }

        // Serialize the collected results to a formatted JSON string.
        string json = JsonSerializer.Serialize(allResults, new JsonSerializerOptions { WriteIndented = true });

        // Determine output path (same directory as input TIFF).
        string outputPath = Path.Combine(Path.GetDirectoryName(tiffPath) ?? "", "output.json");

        // Write JSON to file.
        File.WriteAllText(outputPath, json);
        Console.WriteLine($"Results written to {outputPath}");
    }
}