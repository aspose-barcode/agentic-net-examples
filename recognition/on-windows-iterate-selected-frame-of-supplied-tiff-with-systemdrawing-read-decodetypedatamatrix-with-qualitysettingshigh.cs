// Title: Iterate TIFF frames, decode DataMatrix barcodes, and export results to JSON
// Description: This example loads a multi‑page TIFF file, processes each frame with System.Drawing, decodes any DataMatrix barcodes using Aspose.BarCode at high quality, and writes the decoded texts together with their frame indices to a JSON file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition on multi‑frame images. It showcases the use of Image, BarCodeReader, DecodeType, and QualitySettings classes to extract barcode data from each page of a TIFF. Developers working with batch image processing, high‑throughput scanning, or archival document analysis commonly need this pattern to automate barcode extraction and persist results in a structured format.
// Prompt: On Windows, iterate the selected frame of a supplied TIFF with System.Drawing, read DecodeType.DataMatrix with QualitySettings.HighQuality, and save decoded results with frame indices to JSON.
// Tags: datamatrix, barcode, decoding, tiff, frames, json, aspose.barcode, system.drawing

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

namespace AsposeBarcodeTiffReader
{
    /// <summary>
    /// Represents the decoding outcome for a single frame of a TIFF image.
    /// </summary>
    public class FrameResult
    {
        /// <summary>
        /// Zero‑based index of the processed frame.
        /// </summary>
        public int FrameIndex { get; set; }

        /// <summary>
        /// Collection of decoded barcode texts found in the frame.
        /// </summary>
        public List<string> Barcodes { get; set; } = new List<string>();
    }

    /// <summary>
    /// Entry point for the TIFF barcode decoding example.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Loads a TIFF file, iterates its frames, decodes DataMatrix barcodes with high quality,
        /// and writes the results (including frame indices) to a JSON file.
        /// </summary>
        /// <param name="args">Optional command‑line argument specifying the path to the TIFF file.</param>
        static void Main(string[] args)
        {
            // Determine the input TIFF path (first argument or default sample file).
            string tiffPath = args.Length > 0 ? args[0] : "sample.tiff";
            string outputJson = "decoded_results.json";

            // Verify that the specified TIFF file exists.
            if (!File.Exists(tiffPath))
            {
                Console.WriteLine($"File not found: {tiffPath}");
                return;
            }

            // Container for results from all frames.
            var allResults = new List<FrameResult>();

            // Load the TIFF image using System.Drawing (Aspose.Drawing).
            using (Image tiffImage = Image.FromFile(tiffPath))
            {
                // Get the total number of frames/pages in the TIFF.
                int frameCount = tiffImage.GetFrameCount(FrameDimension.Page);

                // Process each frame individually.
                for (int i = 0; i < frameCount; i++)
                {
                    // Select the current frame as the active image.
                    tiffImage.SelectActiveFrame(FrameDimension.Page, i);

                    // Convert the selected frame to a PNG stream for barcode reading.
                    using (var ms = new MemoryStream())
                    {
                        tiffImage.Save(ms, ImageFormat.Png);
                        ms.Position = 0;

                        // Initialize the barcode reader for DataMatrix symbology.
                        using (var reader = new BarCodeReader(ms, DecodeType.DataMatrix))
                        {
                            // Use high‑quality settings to improve detection accuracy.
                            reader.QualitySettings = QualitySettings.HighQuality;

                            // Perform the barcode scan.
                            BarCodeResult[] results = reader.ReadBarCodes();

                            // Capture results for the current frame.
                            var frameResult = new FrameResult { FrameIndex = i };
                            foreach (var result in results)
                            {
                                if (!string.IsNullOrEmpty(result.CodeText))
                                {
                                    frameResult.Barcodes.Add(result.CodeText);
                                }
                            }

                            // Add the frame's results to the overall collection.
                            allResults.Add(frameResult);
                        }
                    }
                }
            }

            // Serialize the accumulated results to a formatted JSON string.
            string json = JsonSerializer.Serialize(allResults, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON output to the designated file.
            File.WriteAllText(outputJson, json);
            Console.WriteLine($"Decoding completed. Results saved to {outputJson}");
        }
    }
}