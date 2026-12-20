// Title: Decode DataMatrix barcodes from each TIFF frame and export results to JSON
// Description: This example iterates through every page of a multi‑frame TIFF, extracts DataMatrix barcodes using Aspose.BarCode, and writes the decoded texts together with frame indices to a JSON file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition on multi‑frame images using System.Drawing (Aspose.Drawing). Typical use cases include batch processing of scanned documents, extracting encoded data from each page of a TIFF, and persisting results in a structured format. Developers often work with Image, FrameDimension, BarCodeReader, and JsonSerializer to automate barcode extraction workflows.
// Prompt: On Windows, iterate each frame of a supplied TIFF with System.Drawing, read DecodeType.DataMatrix with Timeout=7000 ms, and save decoded results with frame indices to JSON.
// Tags: datamatrix, tiff, barcode, decoding, json, aspose.barcode, aspose.drawing, system.drawing

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;
using Aspose.BarCode.BarCodeRecognition;

namespace TiffDataMatrixReader
{
    /// <summary>
    /// Holds the decoded barcode texts for a specific TIFF frame.
    /// </summary>
    public class FrameResult
    {
        public int FrameIndex { get; set; }
        public List<string> CodeTexts { get; set; }
    }

    /// <summary>
    /// Entry point for the TIFF DataMatrix decoding example.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Reads a TIFF file, decodes DataMatrix barcodes from each frame, and writes the results to a JSON file.
        /// </summary>
        /// <param name="args">Optional command‑line argument specifying the path to the TIFF file.</param>
        static void Main(string[] args)
        {
            // Determine the TIFF file path: use the first argument if provided, otherwise default to "sample.tif".
            string tiffPath = args.Length > 0 ? args[0] : "sample.tif";

            // Verify that the file exists before proceeding.
            if (!File.Exists(tiffPath))
            {
                Console.WriteLine($"File not found: {tiffPath}");
                return;
            }

            // Collect results for all frames.
            var allResults = new List<FrameResult>();

            // Load the multi‑frame TIFF image.
            using (Image tiffImage = Image.FromFile(tiffPath))
            {
                // Get the total number of pages (frames) in the TIFF.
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
                            // Set a timeout of 7 seconds for the recognition process.
                            reader.Timeout = 7000;

                            try
                            {
                                // Perform barcode detection.
                                BarCodeResult[] barcodes = reader.ReadBarCodes();
                                var texts = new List<string>();

                                // Extract non‑empty barcode texts.
                                foreach (var result in barcodes)
                                {
                                    if (!string.IsNullOrEmpty(result.CodeText))
                                    {
                                        texts.Add(result.CodeText);
                                    }
                                }

                                // Store the results for the current frame.
                                allResults.Add(new FrameResult
                                {
                                    FrameIndex = i,
                                    CodeTexts = texts
                                });
                            }
                            catch (RecognitionAbortedException ex)
                            {
                                // Handle timeout or abort scenarios.
                                Console.WriteLine($"Timeout on frame {i}: {ex.Message}");
                                allResults.Add(new FrameResult
                                {
                                    FrameIndex = i,
                                    CodeTexts = new List<string>()
                                });
                            }
                        }
                    }
                }
            }

            // Serialize the collected results to a formatted JSON string.
            string jsonOutput = JsonSerializer.Serialize(allResults, new JsonSerializerOptions { WriteIndented = true });
            string outputPath = "decoded_results.json";

            // Write the JSON output to a file.
            File.WriteAllText(outputPath, jsonOutput);
            Console.WriteLine($"Decoding completed. Results saved to {outputPath}");
        }
    }
}