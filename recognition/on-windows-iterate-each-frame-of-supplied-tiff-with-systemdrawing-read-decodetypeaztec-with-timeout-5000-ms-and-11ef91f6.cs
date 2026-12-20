// Title: Iterate TIFF frames, decode Aztec barcodes, and export results to JSON
// Description: The example loads a multi‑page TIFF, extracts each page as an image, decodes any Aztec barcodes within a 5‑second timeout, and writes the decoded texts together with frame indices to a JSON file.
// Category-Description: This sample belongs to the Aspose.BarCode barcode recognition category, demonstrating how to combine System.Drawing image handling with Aspose.BarCode's BarCodeReader. Typical scenarios include processing multi‑frame image formats (e.g., TIFF) to extract embedded barcodes, applying per‑frame timeouts, and persisting results for downstream analysis. Developers often need to iterate image frames, perform fast recognition, and output structured data such as JSON.
// Prompt: On Windows, iterate each frame of a supplied TIFF with System.Drawing, read DecodeType.Aztec with Timeout=5000 ms, and save decoded results with frame indices to JSON.
// Tags: aztec, barcode, decoding, tiff, frames, json, aspose.barcode, system.drawing, windows

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates how to read each frame of a TIFF file, decode Aztec barcodes using Aspose.BarCode,
/// and serialize the results (frame index and decoded texts) to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Accepts an optional command‑line argument specifying the path to the TIFF file.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the TIFF file path.</param>
    static void Main(string[] args)
    {
        // Determine the TIFF file path: use first argument if provided, otherwise default to "sample.tiff".
        string tiffPath = args.Length > 0 ? args[0] : "sample.tiff";

        // Verify that the file exists before proceeding.
        if (!File.Exists(tiffPath))
        {
            Console.WriteLine($"File not found: {tiffPath}");
            return;
        }

        // Collection to hold decoding results for each frame.
        var results = new List<FrameResult>();

        // Load the TIFF image using System.Drawing (Aspose.Drawing) APIs.
        using (Image tiffImage = Image.FromFile(tiffPath))
        {
            // Get the total number of frames (pages) in the TIFF.
            int frameCount = tiffImage.GetFrameCount(FrameDimension.Page);

            // Iterate over each frame.
            for (int i = 0; i < frameCount; i++)
            {
                // Activate the current frame so it can be processed.
                tiffImage.SelectActiveFrame(FrameDimension.Page, i);

                // Convert the active frame to a PNG stream for barcode reading.
                using (MemoryStream ms = new MemoryStream())
                {
                    tiffImage.Save(ms, ImageFormat.Png);
                    ms.Position = 0; // Reset stream position to the beginning.

                    // List to collect barcode texts found in the current frame.
                    var barcodes = new List<string>();

                    // Initialize the barcode reader for Aztec symbology.
                    using (BarCodeReader reader = new BarCodeReader(ms, DecodeType.Aztec))
                    {
                        // Set a timeout of 5000 ms (5 seconds) for the recognition operation.
                        reader.Timeout = 5000;

                        try
                        {
                            // Perform barcode detection.
                            BarCodeResult[] readResults = reader.ReadBarCodes();

                            // Extract non‑empty barcode texts.
                            foreach (BarCodeResult result in readResults)
                            {
                                if (!string.IsNullOrEmpty(result.CodeText))
                                    barcodes.Add(result.CodeText);
                            }
                        }
                        catch (RecognitionAbortedException)
                        {
                            // Recognition was aborted (e.g., timeout). Continue with next frame.
                        }
                    }

                    // Store the results for the current frame.
                    results.Add(new FrameResult { FrameIndex = i, Barcodes = barcodes });
                }
            }
        }

        // Serialize the collected results to a formatted JSON string.
        string json = JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true });

        // Determine output file path (same directory as the input TIFF).
        string outputPath = Path.Combine(Path.GetDirectoryName(tiffPath) ?? "", "output.json");

        // Write JSON to file.
        File.WriteAllText(outputPath, json);

        Console.WriteLine($"Decoding completed. Results saved to {outputPath}");
    }

    /// <summary>
    /// Simple DTO representing the decoding outcome for a single TIFF frame.
    /// </summary>
    class FrameResult
    {
        /// <summary>
        /// Zero‑based index of the frame within the TIFF.
        /// </summary>
        public int FrameIndex { get; set; }

        /// <summary>
        /// List of decoded barcode texts found in the frame.
        /// </summary>
        public List<string> Barcodes { get; set; }
    }
}