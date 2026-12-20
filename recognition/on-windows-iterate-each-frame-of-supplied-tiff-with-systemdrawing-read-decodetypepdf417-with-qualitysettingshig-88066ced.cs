// Title: Decode PDF417 barcodes from each frame of a multi-page TIFF and export results to JSON
// Description: Demonstrates how to iterate through TIFF frames using System.Drawing, decode PDF417 barcodes with Aspose.BarCode, and write the decoded data with frame indices to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating frame‑by‑frame processing of multi‑page images. It uses Image, FrameDimension, BarCodeReader, DecodeType, and QualitySettings classes to show typical scenarios such as batch scanning of scanned documents. Developers looking for ways to extract barcodes from each page of a TIFF and serialize results will find this pattern useful.
// Prompt: On Windows, iterate each frame of a supplied TIFF with System.Drawing, read DecodeType.Pdf417 with QualitySettings.HighPerformance, and save decoded results with frame indices to JSON.
// Tags: pdf417, barcode, decoding, tiff, multiframe, json, aspose.barcode, system.drawing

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
    /// Represents a single decoded barcode result associated with a specific TIFF frame.
    /// </summary>
    class FrameResult
    {
        /// <summary>Zero‑based index of the TIFF frame where the barcode was found.</summary>
        public int FrameIndex { get; set; }

        /// <summary>Name of the barcode symbology (e.g., "PDF417").</summary>
        public string CodeType { get; set; }

        /// <summary>Decoded text content of the barcode.</summary>
        public string CodeText { get; set; }
    }

    /// <summary>
    /// Reads each page of a multi‑page TIFF, decodes PDF417 barcodes, and writes the results to a JSON file.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Application entry point.
        /// Arguments:
        ///   args[0] – path to the input TIFF file (default: "input.tiff").
        ///   args[1] – path to the output JSON file (default: "output.json").
        /// </summary>
        static void Main(string[] args)
        {
            // Resolve input and output file paths from command‑line arguments or use defaults.
            string tiffPath = args.Length > 0 ? args[0] : "input.tiff";
            string jsonOutputPath = args.Length > 1 ? args[1] : "output.json";

            // Verify that the specified TIFF file exists before proceeding.
            if (!File.Exists(tiffPath))
            {
                Console.WriteLine($"TIFF file not found: {tiffPath}");
                return;
            }

            // Collection that will hold all decoded results across frames.
            var allResults = new List<FrameResult>();

            // Load the TIFF image using Aspose.Drawing (compatible with System.Drawing API).
            using (Image tiffImage = Image.FromFile(tiffPath))
            {
                // Determine how many frames (pages) the TIFF contains.
                int frameCount = tiffImage.GetFrameCount(FrameDimension.Page);

                // Iterate over each frame to perform barcode decoding.
                for (int i = 0; i < frameCount; i++)
                {
                    // Activate the current frame so that subsequent operations target it.
                    tiffImage.SelectActiveFrame(FrameDimension.Page, i);

                    // Convert the active frame to a PNG stream for barcode reading.
                    using (var frameStream = new MemoryStream())
                    {
                        tiffImage.Save(frameStream, Aspose.Drawing.Imaging.ImageFormat.Png);
                        frameStream.Position = 0; // Reset stream position for reading.

                        // Initialize the barcode reader for PDF417 symbology.
                        using (var reader = new BarCodeReader(frameStream, DecodeType.Pdf417))
                        {
                            // Optimize performance by using the high‑performance quality setting.
                            reader.QualitySettings = QualitySettings.HighPerformance;

                            // Read all barcodes present in the current frame.
                            BarCodeResult[] results = reader.ReadBarCodes();

                            // Store each decoded barcode along with its frame index.
                            foreach (var result in results)
                            {
                                allResults.Add(new FrameResult
                                {
                                    FrameIndex = i,
                                    CodeType = result.CodeTypeName,
                                    CodeText = result.CodeText
                                });
                            }
                        }
                    }
                }
            }

            // Serialize the accumulated results to a formatted JSON string.
            string json = JsonSerializer.Serialize(allResults, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON output to the specified file.
            File.WriteAllText(jsonOutputPath, json);

            Console.WriteLine($"Decoding completed. Results saved to {jsonOutputPath}");
        }
    }
}