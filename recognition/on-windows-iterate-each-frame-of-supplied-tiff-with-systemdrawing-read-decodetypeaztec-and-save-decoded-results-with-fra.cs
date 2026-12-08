// Title: Iterate TIFF frames, decode Aztec barcodes, and export results to JSON
// Description: The example loads a multi‑page TIFF, extracts each page as an image, decodes any Aztec barcodes present, and writes the decoded text together with the frame index to a JSON file.
// Category-Description: This sample belongs to the Aspose.BarCode barcode recognition category, demonstrating how to work with multi‑frame images using Aspose.Drawing, read specific barcode symbologies (Aztec) via BarCodeReader, and serialize results. Typical use cases include processing scanned documents, batch barcode extraction from multi‑page files, and generating machine‑readable reports. Developers often need to iterate image frames, perform per‑frame decoding, and output structured data for downstream systems.
// Prompt: On Windows, iterate each frame of a supplied TIFF with System.Drawing, read DecodeType.Aztec, and save decoded results with frame indices to JSON.
// Tags: aztec, barcode, decode, tiff, frames, json, aspose.barcode, aspose.drawing, csharp

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates iterating through each frame of a TIFF image, decoding Aztec barcodes,
/// and saving the decoded results (including frame indices) to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Accepts an optional command‑line argument specifying the path to the TIFF file.
    /// </summary>
    /// <param name="args">Command‑line arguments; args[0] may contain the TIFF file path.</param>
    static void Main(string[] args)
    {
        // Determine the TIFF file path (use first argument or fallback to "sample.tiff")
        string tiffPath = args.Length > 0 ? args[0] : "sample.tiff";

        // Verify that the file exists before proceeding
        if (!File.Exists(tiffPath))
        {
            Console.WriteLine($"File not found: {tiffPath}");
            return;
        }

        // Prepare a collection to hold decoding results for all frames
        var results = new List<Result>();

        // Load the TIFF image using Aspose.Drawing
        using (Image tiffImage = Image.FromFile(tiffPath))
        {
            // Retrieve the total number of frames (pages) in the TIFF
            int frameCount = tiffImage.GetFrameCount(FrameDimension.Page);

            // Iterate over each frame
            for (int i = 0; i < frameCount; i++)
            {
                // Activate the current frame so it can be processed
                tiffImage.SelectActiveFrame(FrameDimension.Page, i);

                // Convert the active frame to PNG and store it in a memory stream
                using (var ms = new MemoryStream())
                {
                    tiffImage.Save(ms, ImageFormat.Png);
                    ms.Position = 0; // Reset stream position for reading

                    // Initialize the barcode reader for Aztec symbology using the PNG stream
                    using (var reader = new BarCodeReader(ms, DecodeType.Aztec))
                    {
                        // Read all Aztec barcodes found in the current frame
                        foreach (BarCodeResult result in reader.ReadBarCodes())
                        {
                            // Add the decoded text and frame index to the results list
                            results.Add(new Result
                            {
                                FrameIndex = i,
                                CodeText = result.CodeText
                            });
                        }
                    }
                }
            }
        }

        // Serialize the collected results to a formatted JSON string
        string json = JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true });

        // Determine the output path (same directory as the source TIFF)
        string outputPath = Path.Combine(Path.GetDirectoryName(tiffPath) ?? "", "output.json");

        // Write the JSON data to the output file
        File.WriteAllText(outputPath, json);

        // Inform the user where the results have been saved
        Console.WriteLine($"Decoded results saved to: {outputPath}");
    }

    /// <summary>
    /// Simple DTO representing a decoded barcode result for a specific TIFF frame.
    /// </summary>
    class Result
    {
        /// <summary>
        /// Zero‑based index of the TIFF frame where the barcode was found.
        /// </summary>
        public int FrameIndex { get; set; }

        /// <summary>
        /// Textual content of the decoded Aztec barcode.
        /// </summary>
        public string CodeText { get; set; }
    }
}