// Title: Decode QR barcodes from each frame of a multi-page TIFF and export results to JSON
// Description: Demonstrates how to load a multi-page TIFF, iterate through its frames using System.Drawing, decode QR codes with Aspose.BarCode, and write the decoded texts with frame indices to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showing how to use the BarCodeReader class with a specific DecodeType (QR) and timeout settings. Typical use cases include processing multi-page image documents (e.g., TIFF) to extract embedded QR codes and exporting the data for further processing. Developers often need to handle frame navigation, set recognition timeouts, and serialize results, which this sample illustrates.
// Prompt: On Windows, iterate each frame of a supplied TIFF with System.Drawing, read DecodeType.QR with Timeout=5000 ms, and save decoded results with frame indices to JSON.
// Tags: qr, barcode, decoding, tiff, frames, json, aspose.barcode, system.drawing

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Sample program that reads each frame of a TIFF file, decodes QR barcodes,
/// and writes the results (including frame indices) to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Holds the decoding result for a single TIFF frame.
    /// </summary>
    class FrameResult
    {
        /// <summary>
        /// Zero‑based index of the processed frame.
        /// </summary>
        public int FrameIndex { get; set; }

        /// <summary>
        /// List of decoded barcode texts found in the frame.
        /// </summary>
        public List<string> Barcodes { get; set; } = new List<string>();
    }

    /// <summary>
    /// Entry point. Expects an optional path to a TIFF file; otherwise uses "sample.tif".
    /// Decodes QR codes from each frame with a 5‑second timeout and saves results to JSON.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument may be the TIFF file path.</param>
    static void Main(string[] args)
    {
        // Determine the TIFF file to process.
        string tiffPath = args.Length > 0 ? args[0] : "sample.tif";

        // Verify that the file exists before proceeding.
        if (!File.Exists(tiffPath))
        {
            Console.WriteLine($"File not found: {tiffPath}");
            return;
        }

        // Collection to store decoding results for all frames.
        var results = new List<FrameResult>();

        // Load the multi‑page TIFF using System.Drawing (Aspose.Drawing).
        using (Image tiffImage = Image.FromFile(tiffPath))
        {
            // Get the total number of frames (pages) in the TIFF.
            int frameCount = tiffImage.GetFrameCount(FrameDimension.Page);

            // Iterate over each frame.
            for (int i = 0; i < frameCount; i++)
            {
                // Activate the current frame.
                tiffImage.SelectActiveFrame(FrameDimension.Page, i);

                // Convert the active frame to a PNG stream for barcode reading.
                using (var ms = new MemoryStream())
                {
                    tiffImage.Save(ms, ImageFormat.Png);
                    ms.Position = 0;

                    // Set up the barcode reader to look for QR codes.
                    BaseDecodeType decodeType = DecodeType.QR;
                    using (var reader = new BarCodeReader(ms, decodeType))
                    {
                        // Apply a 5‑second timeout for recognition.
                        reader.Timeout = 5000;

                        try
                        {
                            // Perform barcode detection.
                            BarCodeResult[] barCodeResults = reader.ReadBarCodes();

                            // Prepare result container for the current frame.
                            var frameResult = new FrameResult { FrameIndex = i };

                            // Collect non‑empty barcode texts.
                            foreach (BarCodeResult result in barCodeResults)
                            {
                                if (!string.IsNullOrEmpty(result.CodeText))
                                {
                                    frameResult.Barcodes.Add(result.CodeText);
                                }
                            }

                            // Add the frame result to the overall list.
                            results.Add(frameResult);
                        }
                        catch (RecognitionAbortedException)
                        {
                            // Timeout occurred; record the frame with no barcodes.
                            Console.WriteLine($"Timeout reached while processing frame {i}");
                            results.Add(new FrameResult { FrameIndex = i });
                        }
                    }
                }
            }
        }

        // Serialize the results to a formatted JSON string.
        string jsonOutput = JsonSerializer.Serialize(
            results,
            new JsonSerializerOptions { WriteIndented = true });

        // Determine output path next to the source TIFF.
        string outputPath = Path.Combine(
            Path.GetDirectoryName(tiffPath) ?? string.Empty,
            "decoded_results.json");

        // Write JSON to file.
        File.WriteAllText(outputPath, jsonOutput);

        Console.WriteLine($"Decoding completed. Results saved to {outputPath}");
    }
}