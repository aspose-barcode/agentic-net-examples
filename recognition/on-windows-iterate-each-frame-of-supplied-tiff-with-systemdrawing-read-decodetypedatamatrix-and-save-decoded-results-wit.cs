// Title: Decode DataMatrix barcodes from each frame of a multi-page TIFF and export to JSON
// Description: This example loads a multi‑page TIFF, extracts each page, decodes any DataMatrix barcodes using Aspose.BarCode, and writes the results (frame index and decoded texts) to a JSON file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition combined with Aspose.Drawing image handling for multi‑frame image formats. The sample shows how to iterate TIFF frames, convert frames to a supported image format, use BarCodeReader with DecodeType.DataMatrix, and serialize results to JSON—common tasks for developers processing scanned documents or batch barcode extraction.
// Prompt: On Windows, iterate each frame of a supplied TIFF with System.Drawing, read DecodeType.DataMatrix, and save decoded results with frame indices to JSON.
// Tags: datamatrix, barcode, decoding, tiff, multiframe, json, aspose.barcode, aspose.drawing

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates decoding DataMatrix barcodes from each frame of a multi‑page TIFF and saving the results to JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional TIFF file path, processes each frame, and writes decoding results to output.json.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the path to the TIFF file.</param>
    static void Main(string[] args)
    {
        // Determine the TIFF file path (first argument or default)
        string tiffPath = args.Length > 0 ? args[0] : "sample.tif";

        // Verify that the file exists; if not, create an empty JSON array and exit
        if (!File.Exists(tiffPath))
        {
            Console.WriteLine($"File not found: {tiffPath}");
            File.WriteAllText("output.json", "[]");
            return;
        }

        // Collection to hold decoding results for each frame
        var results = new List<FrameResult>();

        // Load the multi‑page TIFF using Aspose.Drawing
        using (Image tiffImage = Image.FromFile(tiffPath))
        {
            // Get the total number of frames (pages) in the TIFF
            int frameCount = tiffImage.GetFrameCount(FrameDimension.Page);

            // Iterate over each frame
            for (int i = 0; i < frameCount; i++)
            {
                // Activate the current frame
                tiffImage.SelectActiveFrame(FrameDimension.Page, i);

                // Convert the frame to PNG and store it in a memory stream
                using (var ms = new MemoryStream())
                {
                    tiffImage.Save(ms, ImageFormat.Png);
                    ms.Position = 0; // Reset stream position for reading

                    // Initialize the barcode reader for DataMatrix decoding
                    using (var reader = new BarCodeReader(ms, DecodeType.DataMatrix))
                    {
                        var barcodes = new List<string>();

                        // Read all DataMatrix barcodes in the current frame
                        foreach (BarCodeResult result in reader.ReadBarCodes())
                        {
                            if (!string.IsNullOrEmpty(result.CodeText))
                            {
                                barcodes.Add(result.CodeText);
                            }
                        }

                        // Store the frame index and its decoded barcodes
                        results.Add(new FrameResult(i, barcodes));
                    }
                }
            }
        }

        // Serialize the results list to a formatted JSON string
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(results, jsonOptions);

        // Write the JSON output to a file
        File.WriteAllText("output.json", json);
        Console.WriteLine("Decoding completed. Results saved to output.json");
    }

    // Simple record to hold the index of a frame and its decoded barcode texts
    private record FrameResult(int FrameIndex, List<string> Barcodes);
}