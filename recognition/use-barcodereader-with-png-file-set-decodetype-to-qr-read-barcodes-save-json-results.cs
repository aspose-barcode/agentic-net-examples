// Title: Read QR Code from PNG and export results to JSON
// Description: Demonstrates using Aspose.BarCode's BarCodeReader to decode QR codes from a PNG image and serialize the detection details to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to configure BarCodeReader with a specific DecodeType, iterate over detected barcodes, and extract metadata such as code text, type, region, and angle. Developers commonly use these APIs for batch processing of images, generating reports, or integrating barcode data into downstream systems.
// Prompt: Use BarCodeReader with PNG file, set DecodeType to QR, read barcodes, save JSON results.
// Tags: qr, barcode, reading, json, aspose.barcode, barcodereader, decode type

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

namespace BarcodeReadExample
{
    /// <summary>
    /// Demonstrates reading QR barcodes from a PNG image and saving the results as JSON.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point. Accepts optional image path argument, reads QR codes, and writes detection data to results.json.
        /// </summary>
        static void Main(string[] args)
        {
            // Determine the image file to process: use first argument or default to "sample.png".
            string imagePath = args.Length > 0 ? args[0] : "sample.png";
            string jsonPath = "results.json";

            // Verify that the specified image file exists before proceeding.
            if (!File.Exists(imagePath))
            {
                Console.WriteLine($"Image file not found: {imagePath}");
                return;
            }

            // Configure the reader to look for QR codes only.
            BaseDecodeType decodeType = DecodeType.QR;
            var resultsList = new List<BarcodeReadResult>();

            // Open the image with BarCodeReader and iterate over all detected barcodes.
            using (var reader = new BarCodeReader(imagePath, decodeType))
            {
                foreach (var result in reader.ReadBarCodes())
                {
                    // Extract the bounding rectangle of the detected barcode region.
                    var bounds = result.Region.Rectangle;

                    // Populate a result object with relevant details.
                    var readResult = new BarcodeReadResult
                    {
                        CodeText = result.CodeText,
                        CodeTypeName = result.CodeTypeName,
                        ReadingQuality = result.ReadingQuality,
                        RegionX = bounds.X,
                        RegionY = bounds.Y,
                        RegionWidth = bounds.Width,
                        RegionHeight = bounds.Height,
                        Angle = result.Region.Angle
                    };

                    // Add the populated result to the collection.
                    resultsList.Add(readResult);
                }
            }

            // Serialize the collection of results to a formatted JSON string.
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(resultsList, options);

            // Write the JSON output to the specified file.
            File.WriteAllText(jsonPath, json);
            Console.WriteLine($"Results saved to {jsonPath}");
        }
    }

    /// <summary>
    /// Represents the data extracted from a single barcode detection.
    /// </summary>
    public class BarcodeReadResult
    {
        public string CodeText { get; set; }
        public string CodeTypeName { get; set; }
        public double ReadingQuality { get; set; }
        public float RegionX { get; set; }
        public float RegionY { get; set; }
        public float RegionWidth { get; set; }
        public float RegionHeight { get; set; }
        public double Angle { get; set; }
    }
}