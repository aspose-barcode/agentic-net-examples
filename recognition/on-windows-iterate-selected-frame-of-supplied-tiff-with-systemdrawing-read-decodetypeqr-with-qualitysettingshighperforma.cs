// Title: Decode QR barcodes from each frame of a TIFF and export results to JSON
// Description: Demonstrates how to iterate through TIFF frames using System.Drawing, decode QR codes with Aspose.BarCode, and write the decoded data with frame indices to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode image processing and barcode recognition category. It shows how to use Aspose.Drawing to load multi‑page TIFF images, select individual frames, and employ the BarCodeReader with QualitySettings.HighPerformance to recognize QR symbology. Typical use cases include batch processing of scanned documents or multi‑page images where each page may contain a QR code that needs to be extracted and stored in a structured format such as JSON.
// Prompt: On Windows, iterate the selected frame of a supplied TIFF with System.Drawing, read DecodeType.QR with QualitySettings.HighPerformance, and save decoded results with frame indices to JSON.
// Tags: qr, barcode, decoding, tiff, multiframe, json, aspose.barcode, aspose.drawing, qualitysettings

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
    /// Represents a decoded barcode result with its originating frame index.
    /// </summary>
    class DecodedResult
    {
        public int FrameIndex { get; set; }
        public string CodeTypeName { get; set; }
        public string CodeText { get; set; }
    }

    /// <summary>
    /// Reads QR barcodes from each frame of a TIFF file and saves the results to a JSON file.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point of the application.
        /// </summary>
        /// <param name="args">Command‑line arguments; the first argument may specify the TIFF file path.</param>
        static void Main(string[] args)
        {
            // Determine the TIFF file path from arguments or use a default sample.
            string tiffPath = args.Length > 0 ? args[0] : "sample.tif";

            // Verify that the specified file exists before proceeding.
            if (!File.Exists(tiffPath))
            {
                Console.WriteLine($"File not found: {tiffPath}");
                return;
            }

            // Collection to hold decoding results from all frames.
            var decodedResults = new List<DecodedResult>();

            // Load the TIFF image using Aspose.Drawing.
            using (Image image = Image.FromFile(tiffPath))
            {
                // Get the total number of frames (pages) in the TIFF.
                int frameCount = image.GetFrameCount(FrameDimension.Page);

                // Iterate over each frame.
                for (int i = 0; i < frameCount; i++)
                {
                    // Activate the current frame for processing.
                    image.SelectActiveFrame(FrameDimension.Page, i);

                    // Convert the active frame to a PNG stream for barcode reading.
                    using (var ms = new MemoryStream())
                    {
                        image.Save(ms, ImageFormat.Png);
                        ms.Position = 0;

                        // Initialize the barcode reader for QR codes.
                        using (var reader = new BarCodeReader(ms, DecodeType.QR))
                        {
                            // Use high‑performance settings to speed up decoding.
                            reader.QualitySettings = QualitySettings.HighPerformance;

                            // Read all QR barcodes present in the current frame.
                            foreach (BarCodeResult result in reader.ReadBarCodes())
                            {
                                // Store the result along with the frame index.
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

            // Serialize the collected results to a formatted JSON string.
            string jsonOutput = JsonSerializer.Serialize(decodedResults, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON output to a file.
            string outputPath = "decoded_results.json";
            File.WriteAllText(outputPath, jsonOutput);

            Console.WriteLine($"Decoding complete. Results saved to {outputPath}");
        }
    }
}