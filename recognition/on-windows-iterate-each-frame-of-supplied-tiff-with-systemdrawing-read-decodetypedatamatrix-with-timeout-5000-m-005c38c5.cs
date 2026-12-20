// Title: Decode DataMatrix barcodes from each frame of a TIFF and export results to JSON
// Description: Demonstrates how to iterate through all pages of a multi-frame TIFF using System.Drawing, decode DataMatrix barcodes with a 5‑second timeout, and write the decoded text along with frame indices to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the use of BarCodeReader for DataMatrix decoding. It covers loading images with Aspose.Drawing, handling multi-frame TIFFs, configuring recognition timeout, and serializing results with System.Text.Json. Developers working on batch barcode extraction from multi-page documents will find this pattern useful.
// Prompt: On Windows, iterate each frame of a supplied TIFF with System.Drawing, read DecodeType.DataMatrix with Timeout=5000 ms, and save decoded results with frame indices to JSON.
// Tags: datamatrix, barcode decoding, json output, aspose.barcode, aspose.drawing, tiff frames

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Sample program that reads a multi-frame TIFF, decodes DataMatrix barcodes from each frame,
/// and writes the results (frame index, code text, and code type) to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Expects an optional command‑line argument specifying the path to the TIFF file.
    /// </summary>
    /// <param name="args">Command‑line arguments.</param>
    static void Main(string[] args)
    {
        // Determine the input TIFF path; default to "sample.tif" if not provided.
        string tiffPath = args.Length > 0 ? args[0] : "sample.tif";
        string jsonOutputPath = "results.json";

        // Verify that the TIFF file exists before proceeding.
        if (!File.Exists(tiffPath))
        {
            Console.WriteLine($"File not found: {tiffPath}");
            return;
        }

        // Collection to hold decoding results for all frames.
        var results = new List<ResultItem>();

        // Load the TIFF image using Aspose.Drawing.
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

                    // Initialize the barcode reader for DataMatrix symbology.
                    using (var reader = new BarCodeReader(ms, DecodeType.DataMatrix))
                    {
                        // Set a 5‑second timeout for the recognition process.
                        reader.Timeout = 5000;

                        try
                        {
                            // Perform barcode detection on the current frame.
                            BarCodeResult[] barCodes = reader.ReadBarCodes();

                            // Store each detected barcode along with its frame index.
                            foreach (var barCode in barCodes)
                            {
                                results.Add(new ResultItem
                                {
                                    FrameIndex = i,
                                    CodeText = barCode.CodeText,
                                    CodeTypeName = barCode.CodeTypeName
                                });
                            }
                        }
                        catch (RecognitionAbortedException ex)
                        {
                            // Log timeout occurrences without halting the entire process.
                            Console.WriteLine($"Timeout on frame {i}: {ex.Message}");
                        }
                    }
                }
            }
        }

        // Serialize the results list to a formatted JSON string.
        string json = JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true });

        // Write the JSON output to the specified file.
        File.WriteAllText(jsonOutputPath, json);
        Console.WriteLine($"Decoding completed. Results saved to {jsonOutputPath}");
    }

    /// <summary>
    /// Simple DTO representing a decoded barcode result for a specific TIFF frame.
    /// </summary>
    class ResultItem
    {
        public int FrameIndex { get; set; }
        public string CodeText { get; set; }
        public string CodeTypeName { get; set; }
    }
}