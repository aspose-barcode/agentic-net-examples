// Title: Decode Postal Barcodes from PNG and Export Results to JSON
// Description: Demonstrates reading a PNG image containing postal barcode symbologies using Aspose.BarCode, configuring single‑threaded processing, and writing the decoded information to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader with specific DecodeType settings and ProcessorSettings for controlled threading. Typical use cases include batch processing of postal barcodes where deterministic performance is required. Developers often need to configure decoding options, extract code text, type, and quality, and serialize results for downstream systems.
// Prompt: Read a supplied PNG using DecodeType.PostalTypes and BarCodeReader.ProcessorSettings (UseAllCores=false, UseOnlyThisCoresCount=1, MaxAdditionalAllowedThreads=0), decode, and save results to JSON.
// Tags: postal barcode,decode,json,aspose.barcode,barcodereader,processorsettings

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

namespace BarcodeDecodeExample
{
    /// <summary>
    /// Simple DTO that holds the information extracted from a decoded barcode.
    /// </summary>
    public class BarcodeResultInfo
    {
        public string CodeText { get; set; }
        public string CodeTypeName { get; set; }
        public double ReadingQuality { get; set; }
    }

    /// <summary>
    /// Entry point of the example that reads a PNG, decodes postal barcodes, and writes results to JSON.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Main method orchestrates the decoding workflow.
        /// </summary>
        /// <param name="args">Command‑line arguments (not used).</param>
        static void Main(string[] args)
        {
            // Input PNG containing postal barcodes and output JSON file paths.
            string inputPath = "barcode.png";
            string outputPath = "results.json";

            // Verify that the input file exists before attempting to read.
            if (!File.Exists(inputPath))
            {
                Console.WriteLine($"Input file not found: {inputPath}");
                return;
            }

            // Configure the BarCodeReader to use a single thread for deterministic performance.
            BarCodeReader.ProcessorSettings.UseAllCores = false;
            BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 1;
            BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 0;

            // Set the decode type to include all postal barcode symbologies.
            BaseDecodeType decodeType = DecodeType.PostalTypes;
            var decodedResults = new List<BarcodeResultInfo>();

            // Open the image with BarCodeReader and read all matching barcodes.
            using (var reader = new BarCodeReader(inputPath, decodeType))
            {
                BarCodeResult[] results = reader.ReadBarCodes();
                foreach (var result in results)
                {
                    // Map the raw BarCodeResult to the DTO for JSON serialization.
                    var info = new BarcodeResultInfo
                    {
                        CodeText = result.CodeText,
                        CodeTypeName = result.CodeTypeName,
                        ReadingQuality = result.ReadingQuality
                    };
                    decodedResults.Add(info);
                }
            }

            // Serialize the list of results to a formatted JSON string.
            string json = JsonSerializer.Serialize(decodedResults, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputPath, json);

            // Inform the user about the operation outcome.
            Console.WriteLine($"Decoded {decodedResults.Count} barcode(s). Results saved to {outputPath}");
        }
    }
}