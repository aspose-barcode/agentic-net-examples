// Title: Decode Aztec barcodes from each frame of a TIFF and export results to JSON
// Description: The example loads a multi‑page TIFF, extracts each page as an image, decodes Aztec barcodes with a 10‑second timeout, and writes the decoded data together with frame indices to a JSON file.
// Category-Description: This sample belongs to the barcode recognition category of Aspose.BarCode for .NET. It demonstrates using BarCodeReader to recognize specific symbologies in raster images, handling multi‑frame documents, and exporting results. Developers often need to process scanned documents, extract barcodes from each page, and integrate the data into downstream systems.
// Prompt: On Windows, iterate each frame of a supplied TIFF with System.Drawing, read DecodeType.Aztec with Timeout=10000 ms, and save decoded results with frame indices to JSON.
// Tags: aztec, barcode, decoding, tiff, frames, json, aspose.barcode, system.drawing

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates how to read Aztec barcodes from each frame of a multi‑page TIFF file
/// and serialize the results (including frame indices) to a JSON document.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments; the first argument may specify the TIFF file path.</param>
    static void Main(string[] args)
    {
        // Determine the TIFF file path: use the first argument if provided, otherwise default to "sample.tiff".
        string tiffPath = args.Length > 0 ? args[0] : "sample.tiff";

        // Verify that the specified file exists before proceeding.
        if (!File.Exists(tiffPath))
        {
            Console.WriteLine($"File not found: {tiffPath}");
            return;
        }

        // Prepare a collection to hold decoding results for all frames.
        var allResults = new List<FrameResult>();

        // Load the TIFF image using System.Drawing (Aspose.Drawing) APIs.
        using (Image tiffImage = Image.FromFile(tiffPath))
        {
            // Retrieve the total number of frames (pages) in the TIFF.
            int frameCount = tiffImage.GetFrameCount(FrameDimension.Page);

            // Iterate over each frame in the TIFF.
            for (int i = 0; i < frameCount; i++)
            {
                // Activate the current frame so it can be processed.
                tiffImage.SelectActiveFrame(FrameDimension.Page, i);

                // Convert the active frame to PNG format and store it in a memory stream.
                using (var ms = new MemoryStream())
                {
                    tiffImage.Save(ms, ImageFormat.Png);
                    ms.Position = 0; // Reset stream position for reading.

                    // Initialize a result holder for the current frame.
                    var frameResult = new FrameResult { FrameIndex = i, Barcodes = new List<BarcodeInfo>() };

                    // Create a BarCodeReader configured for Aztec symbology.
                    using (var reader = new BarCodeReader(ms, DecodeType.Aztec))
                    {
                        // Set a timeout of 10 seconds (10000 ms) for the recognition process.
                        reader.Timeout = 10000; // milliseconds

                        try
                        {
                            // Perform barcode detection on the current frame.
                            BarCodeResult[] results = reader.ReadBarCodes();

                            // Populate the frame result with each detected barcode.
                            foreach (BarCodeResult result in results)
                            {
                                frameResult.Barcodes.Add(new BarcodeInfo
                                {
                                    CodeType = result.CodeTypeName,
                                    CodeText = result.CodeText
                                });
                            }
                        }
                        catch (RecognitionAbortedException ex)
                        {
                            // Handle timeout or abort scenarios gracefully.
                            Console.WriteLine($"Recognition timeout on frame {i}: {ex.Message}");
                        }
                    }

                    // Add the completed frame result to the overall collection.
                    allResults.Add(frameResult);
                }
            }
        }

        // Serialize the collection of frame results to a formatted JSON string.
        string jsonOutput = JsonSerializer.Serialize(allResults, new JsonSerializerOptions { WriteIndented = true });

        // Determine the output file path (same directory as the input TIFF).
        string outputPath = Path.Combine(Path.GetDirectoryName(tiffPath) ?? "", "output.json");

        // Write the JSON data to the output file.
        File.WriteAllText(outputPath, jsonOutput);

        // Inform the user that processing is complete.
        Console.WriteLine($"Decoding completed. Results saved to {outputPath}");
    }

    // Helper class representing the decoding result for a single frame.
    class FrameResult
    {
        public int FrameIndex { get; set; }
        public List<BarcodeInfo> Barcodes { get; set; }
    }

    // Helper class representing an individual barcode's type and text.
    class BarcodeInfo
    {
        public string CodeType { get; set; }
        public string CodeText { get; set; }
    }
}