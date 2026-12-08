// Title: Decode PDF417 barcodes from each frame of a TIFF and export results to JSON
// Description: Loads a multi‑page TIFF, extracts each page as an image, decodes PDF417 barcodes using Aspose.BarCode, and writes the decoded texts together with frame indices to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode image‑processing and barcode‑recognition category. It demonstrates how to work with multi‑frame images (TIFF) using Aspose.Drawing, apply the BarCodeReader (Aspose.BarCode) to detect specific symbologies (PDF417), and serialize the results. Developers often need to batch‑process scanned documents, extract barcodes from each page, and store the data in a structured format such as JSON for downstream systems.
// Prompt: On Windows, iterate each frame of a supplied TIFF with System.Drawing, read DecodeType.Pdf417, and save decoded results with frame indices to JSON.
// Tags: pdf417, decoding, json, aspose.barcode, aspose.drawing, tiff, frames

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates how to decode PDF417 barcodes from each frame of a TIFF file
/// and serialize the results (frame index and decoded texts) to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Accepts an optional TIFF file path argument,
    /// processes each frame, decodes PDF417 barcodes, and writes the output JSON.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument may be the TIFF file path.</param>
    static void Main(string[] args)
    {
        // Determine the TIFF file to process (use default if none supplied)
        string tiffPath = args.Length > 0 ? args[0] : "sample.tiff";

        // Verify that the file exists before proceeding
        if (!File.Exists(tiffPath))
        {
            Console.WriteLine($"File not found: {tiffPath}");
            return;
        }

        // Collection to hold decoding results for each frame
        var results = new List<FrameResult>();

        // Load the multi‑page TIFF using Aspose.Drawing.Image
        using (Image tiffImage = Image.FromFile(tiffPath))
        {
            // Get the total number of frames (pages) in the TIFF
            int frameCount = tiffImage.GetFrameCount(FrameDimension.Page);

            // Iterate over each frame
            for (int i = 0; i < frameCount; i++)
            {
                // Activate the current frame so it can be saved/processed
                tiffImage.SelectActiveFrame(FrameDimension.Page, i);

                // Convert the active frame to a PNG stream (BarCodeReader works with streams)
                using (var ms = new MemoryStream())
                {
                    tiffImage.Save(ms, ImageFormat.Png);
                    ms.Position = 0; // Reset stream position for reading

                    // Prepare a result holder for this frame
                    var frameResult = new FrameResult
                    {
                        FrameIndex = i,
                        Barcodes = new List<string>()
                    };

                    // Initialize the barcode reader for PDF417 symbology
                    using (var reader = new BarCodeReader(ms, DecodeType.Pdf417))
                    {
                        // Read all barcodes found in the current frame
                        foreach (BarCodeResult result in reader.ReadBarCodes())
                        {
                            frameResult.Barcodes.Add(result.CodeText);
                        }
                    }

                    // Add the frame's results to the overall collection
                    results.Add(frameResult);
                }
            }
        }

        // Serialize the results list to a formatted JSON string
        string json = JsonSerializer.Serialize(
            results,
            new JsonSerializerOptions { WriteIndented = true });

        // Determine output path (same directory as input TIFF)
        string outputPath = Path.Combine(
            Path.GetDirectoryName(tiffPath) ?? string.Empty,
            "output.json");

        // Write JSON to file
        File.WriteAllText(outputPath, json);

        Console.WriteLine($"Decoding complete. Results saved to {outputPath}");
    }

    /// <summary>
    /// Simple DTO representing the decoding outcome for a single TIFF frame.
    /// </summary>
    class FrameResult
    {
        /// <summary>Zero‑based index of the frame within the TIFF.</summary>
        public int FrameIndex { get; set; }

        /// <summary>List of decoded barcode texts found in the frame.</summary>
        public List<string> Barcodes { get; set; }
    }
}