// Title: Iterate TIFF frames, decode QR barcodes, and export results to JSON
// Description: Demonstrates how to load a multi‑page TIFF, extract each page as an image, decode QR codes using Aspose.BarCode, and write the decoded texts with frame indices to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode image processing and barcode recognition category. It shows how to combine Aspose.Drawing for image handling with Aspose.BarCode's BarCodeReader to recognize specific symbologies (QR) across multiple frames. Developers often need to batch‑process multi‑page documents such as TIFFs, extract barcodes, and store results in a structured format like JSON for downstream systems.
// Prompt: On Windows, iterate each frame of a supplied TIFF with System.Drawing, read DecodeType.QR, and save decoded results with frame indices to JSON.
// Tags: qr,barcode,recognition,json,aspose.barcode,aspose.drawing,tiff,frame,decode

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates decoding QR barcodes from each frame of a TIFF file and saving the results to JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Holds the decoding result for a single TIFF frame.
    /// </summary>
    public class FrameResult
    {
        /// <summary>
        /// Zero‑based index of the TIFF frame.
        /// </summary>
        public int FrameIndex { get; set; }

        /// <summary>
        /// List of decoded barcode texts found in the frame.
        /// </summary>
        public List<string> Barcodes { get; set; } = new List<string>();
    }

    /// <summary>
    /// Entry point. Processes the supplied TIFF, decodes QR codes per frame, and writes results to a JSON file.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the path to the TIFF file.</param>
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

        // Collection to store decoding results for all frames.
        var results = new List<FrameResult>();

        // Load the TIFF image using Aspose.Drawing.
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

                    // Initialize the barcode reader to look for QR codes.
                    using (BarCodeReader reader = new BarCodeReader(ms, DecodeType.QR))
                    {
                        var frameResult = new FrameResult { FrameIndex = i };

                        // Read all QR barcodes present in the current frame.
                        foreach (BarCodeResult result in reader.ReadBarCodes())
                        {
                            frameResult.Barcodes.Add(result.CodeText);
                        }

                        // Add the frame's results to the overall collection.
                        results.Add(frameResult);
                    }
                }
            }
        }

        // Serialize the results to a formatted JSON string.
        string json = JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true });

        // Determine output path next to the source TIFF.
        string outputPath = Path.Combine(Path.GetDirectoryName(tiffPath) ?? "", "tiff_decode_results.json");

        // Write JSON to file.
        File.WriteAllText(outputPath, json);

        Console.WriteLine($"Decoding completed. Results saved to: {outputPath}");
    }
}