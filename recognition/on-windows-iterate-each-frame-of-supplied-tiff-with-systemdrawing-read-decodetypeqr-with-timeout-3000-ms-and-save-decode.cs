// Title: Decode QR codes from each frame of a multi-page TIFF and export results to JSON
// Description: Demonstrates how to iterate through TIFF frames using System.Drawing, decode QR barcodes with Aspose.BarCode, and write the decoded text along with frame indices to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating frame‑by‑frame image processing with Image and BarCodeReader. It shows typical usage of Image, FrameDimension, BarCodeReader, and JsonSerializer for batch decoding scenarios such as processing scanned documents or multi‑page receipts. Developers often need to extract barcodes from each page of a multi‑page image and persist the results in a structured format.
// Prompt: On Windows, iterate each frame of a supplied TIFF with System.Drawing, read DecodeType.QR with Timeout=3000 ms, and save decoded results with frame indices to JSON.
// Tags: qr, barcode, recognition, tiff, frames, json, aspose.barcode, system.drawing

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Sample program that reads QR barcodes from each frame of a TIFF file and writes the results to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Expects an optional argument specifying the path to the TIFF file.
    /// </summary>
    /// <param name="args">Command‑line arguments.</param>
    static void Main(string[] args)
    {
        // Determine the TIFF file path (use first argument or fallback to "sample.tiff").
        string tiffPath = args.Length > 0 ? args[0] : "sample.tiff";

        // Verify that the file exists before proceeding.
        if (!File.Exists(tiffPath))
        {
            Console.WriteLine($"File not found: {tiffPath}");
            return;
        }

        // Collection to hold decoded barcode information for all frames.
        var decodedResults = new List<DecodedResult>();

        // Load the multi‑page TIFF image.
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
                using (var ms = new MemoryStream())
                {
                    tiffImage.Save(ms, ImageFormat.Png);
                    ms.Position = 0;

                    // Set up the barcode reader to look for QR codes.
                    BaseDecodeType decodeType = DecodeType.QR;
                    using (BarCodeReader reader = new BarCodeReader(ms, decodeType))
                    {
                        // Configure a 3‑second timeout for the recognition operation.
                        reader.Timeout = 3000;
                        try
                        {
                            // Perform barcode detection on the current frame.
                            BarCodeResult[] results = reader.ReadBarCodes();

                            // Store each detected barcode with its frame index.
                            foreach (BarCodeResult result in results)
                            {
                                decodedResults.Add(new DecodedResult
                                {
                                    FrameIndex = i,
                                    CodeType = result.CodeTypeName,
                                    CodeText = result.CodeText
                                });
                            }
                        }
                        catch (RecognitionAbortedException ex)
                        {
                            // Log timeout occurrences without halting the whole process.
                            Console.WriteLine($"Timeout on frame {i}: {ex.Message}");
                        }
                    }
                }
            }
        }

        // Serialize the collected results to a formatted JSON string.
        string jsonOutput = JsonSerializer.Serialize(decodedResults, new JsonSerializerOptions { WriteIndented = true });

        // Determine the output file path (same directory as the source TIFF).
        string outputPath = Path.Combine(Path.GetDirectoryName(tiffPath) ?? "", "decoded_results.json");

        // Write the JSON data to disk.
        File.WriteAllText(outputPath, jsonOutput);
        Console.WriteLine($"Decoded results saved to: {outputPath}");
    }
}

/// <summary>
/// Simple DTO representing a decoded barcode result for a specific TIFF frame.
/// </summary>
class DecodedResult
{
    public int FrameIndex { get; set; }
    public string CodeType { get; set; }
    public string CodeText { get; set; }
}