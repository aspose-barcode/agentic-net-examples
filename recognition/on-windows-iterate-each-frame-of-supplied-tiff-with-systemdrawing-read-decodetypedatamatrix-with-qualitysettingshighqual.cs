// Title: Iterate TIFF frames, decode DataMatrix barcodes, and export results to JSON
// Description: Demonstrates how to load a multi‑page TIFF, extract each frame, decode DataMatrix barcodes using Aspose.BarCode with high quality settings, and write the decoded information together with frame indices to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category. It shows how to use the BarCodeReader class with DecodeType.DataMatrix, configure QualitySettings, and process images from System.Drawing (or Aspose.Drawing) frame by frame. Typical use cases include batch processing of scanned documents, extracting barcodes from multi‑page TIFFs, and exporting results for further analysis. Developers often need to iterate image frames, decode specific symbologies, and serialize results to formats like JSON.
// Prompt: On Windows, iterate each frame of a supplied TIFF with System.Drawing, read DecodeType.DataMatrix with QualitySettings.HighQuality, and save decoded results with frame indices to JSON.
// Tags: datamatrix, barcode, decoding, tiff, multiframe, json, aspose.barcode, qualitysettings, highquality

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

namespace AsposeBarCodeTiffReader
{
    /// <summary>
    /// Represents a single decoded barcode result, including the source frame index.
    /// </summary>
    public class DecodedResult
    {
        public int FrameIndex { get; set; }
        public string CodeTypeName { get; set; }
        public string CodeText { get; set; }
    }

    /// <summary>
    /// Reads a multi‑page TIFF, decodes DataMatrix barcodes from each frame, and writes the results to a JSON file.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Application entry point. Accepts an optional TIFF file path argument.
        /// </summary>
        /// <param name="args">Command‑line arguments; first argument is the TIFF file path.</param>
        static void Main(string[] args)
        {
            // Determine the TIFF file to process (use first argument or default to "sample.tiff").
            string tiffPath = args.Length > 0 ? args[0] : "sample.tiff";

            // Verify that the file exists before proceeding.
            if (!File.Exists(tiffPath))
            {
                Console.WriteLine($"File not found: {tiffPath}");
                return;
            }

            // Collection to hold all decoded results across frames.
            var decodedResults = new List<DecodedResult>();

            // Load the TIFF image using Aspose.Drawing (compatible with System.Drawing API).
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
                    using (var ms = new MemoryStream())
                    {
                        tiffImage.Save(ms, ImageFormat.Png);
                        ms.Position = 0; // Reset stream position to the beginning.

                        // Initialize the barcode reader for DataMatrix symbology.
                        using (var reader = new BarCodeReader(ms, DecodeType.DataMatrix))
                        {
                            // Use high‑quality settings to improve detection accuracy.
                            reader.QualitySettings = QualitySettings.HighQuality;

                            // Read all barcodes present in the current frame.
                            BarCodeResult[] results = reader.ReadBarCodes();

                            // Store each decoded result with its corresponding frame index.
                            foreach (var result in results)
                            {
                                decodedResults.Add(new DecodedResult
                                {
                                    FrameIndex = i,
                                    CodeTypeName = result.CodeTypeName,
                                    CodeText = result.CodeText
                                });
                            }
                        }
                    }
                }
            }

            // Serialize the list of results to a formatted JSON string.
            string jsonOutput = JsonSerializer.Serialize(decodedResults, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON output to a file.
            string outputPath = "decoded_results.json";
            File.WriteAllText(outputPath, jsonOutput);
            Console.WriteLine($"Decoded results saved to {outputPath}");
        }
    }
}