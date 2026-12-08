// Title: Iterate TIFF frames and decode QR barcodes to JSON
// Description: Demonstrates reading each page of a multi‑frame TIFF, decoding QR codes with high‑performance settings, and writing the results with frame indices to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode image‑processing category, illustrating how to combine System.Drawing image handling with Aspose.BarCode's BarCodeReader. Typical use cases include batch processing of scanned documents, extracting QR data from multi‑page TIFFs, and exporting results for downstream systems. Developers often need to work with FrameDimension, QualitySettings, and JSON serialization when automating barcode extraction pipelines.
// Prompt: On Windows, iterate each frame of a supplied TIFF with System.Drawing, read DecodeType.QR with QualitySettings.HighPerformance, and save decoded results with frame indices to JSON.
// Tags: qr,barcode,decode,highperformance,json,system.drawing,tiff,frame,aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;
using Aspose.BarCode.BarCodeRecognition;

namespace AsposeBarcodeTiffReader
{
    /// <summary>
    /// Represents the decoding result for a single TIFF frame.
    /// </summary>
    public class FrameResult
    {
        /// <summary>
        /// Zero‑based index of the frame within the TIFF file.
        /// </summary>
        public int FrameIndex { get; set; }

        /// <summary>
        /// Collection of decoded QR code texts found in the frame.
        /// </summary>
        public List<string> CodeTexts { get; set; } = new List<string>();
    }

    /// <summary>
    /// Demonstrates iterating TIFF frames, decoding QR barcodes, and exporting results to JSON.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point of the example. Processes the input TIFF and writes decoding results to a JSON file.
        /// </summary>
        static void Main()
        {
            // Input TIFF file path and output JSON file path.
            string tiffPath = "input.tif";
            string jsonOutputPath = "output.json";

            // Verify that the input file exists before proceeding.
            if (!File.Exists(tiffPath))
            {
                Console.WriteLine($"File not found: {tiffPath}");
                return;
            }

            // List to hold decoding results for all frames.
            var allResults = new List<FrameResult>();

            // Load the multi‑frame TIFF image.
            using (Image tiffImage = Image.FromFile(tiffPath))
            {
                // Determine the number of pages (frames) in the TIFF.
                int frameCount = tiffImage.GetFrameCount(FrameDimension.Page);

                // Iterate over each frame.
                for (int i = 0; i < frameCount; i++)
                {
                    // Activate the current frame for processing.
                    tiffImage.SelectActiveFrame(FrameDimension.Page, i);

                    // Convert the active frame to a PNG stream for barcode reading.
                    using (var ms = new MemoryStream())
                    {
                        tiffImage.Save(ms, ImageFormat.Png);
                        ms.Position = 0;

                        // Prepare a result container for the current frame.
                        var frameResult = new FrameResult { FrameIndex = i };

                        // Initialize the barcode reader for QR codes.
                        using (var reader = new BarCodeReader(ms, DecodeType.QR))
                        {
                            // Use high‑performance quality settings.
                            reader.QualitySettings = QualitySettings.HighPerformance;

                            // Read all QR barcodes in the current frame.
                            foreach (var result in reader.ReadBarCodes())
                            {
                                if (!string.IsNullOrEmpty(result.CodeText))
                                {
                                    frameResult.CodeTexts.Add(result.CodeText);
                                }
                            }
                        }

                        // Add the frame's results to the overall collection.
                        allResults.Add(frameResult);
                    }
                }
            }

            // Serialize the results to formatted JSON.
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(allResults, jsonOptions);
            File.WriteAllText(jsonOutputPath, json);

            Console.WriteLine($"Decoding complete. Results saved to {jsonOutputPath}");
        }
    }
}