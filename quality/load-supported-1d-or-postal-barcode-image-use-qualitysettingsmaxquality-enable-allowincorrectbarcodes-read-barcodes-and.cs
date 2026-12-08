// Title: Read Barcode from Image with Maximum Quality and Output JSON
// Description: Demonstrates loading a generated 1D barcode image, configuring the reader for maximum quality, allowing incorrect barcodes, and serializing decoded results with reading quality to JSON.
// Category-Description: This example belongs to the Aspose.BarCode reading operations collection. It showcases the use of BarCodeReader, QualitySettings, and related classes to decode barcodes from images. Typical use cases include high‑quality barcode scanning, handling imperfect barcodes, and exporting results for downstream processing. Developers often need to adjust quality settings, enable tolerance for damaged codes, and output data in formats such as JSON.
// Prompt: Load a supported 1D or postal barcode image, use QualitySettings.MaxQuality, enable AllowIncorrectBarcodes, read barcodes, and write all decoded texts with reading quality to JSON.
// Tags: barcode, 1d, reading, json, qualitysettings, allowincorrectbarcodes, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a barcode, reads it with maximum quality settings,
/// allows incorrect barcodes, and outputs the decoded text and reading quality as JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a temporary barcode image, reads it,
    /// and prints the decoding results in JSON format.
    /// </summary>
    static void Main()
    {
        // Create a temporary file path for the generated barcode image
        string tempImagePath = Path.Combine(Path.GetTempPath(), "sample_" + Guid.NewGuid().ToString("N") + ".png");

        try
        {
            // -----------------------------------------------------------------
            // Generate a Code128 barcode and save it as a PNG image
            // -----------------------------------------------------------------
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
            {
                generator.Save(tempImagePath, BarCodeImageFormat.Png);
            }

            // Verify that the image was created successfully
            if (!File.Exists(tempImagePath))
            {
                Console.WriteLine("Failed to create barcode image.");
                return;
            }

            // -----------------------------------------------------------------
            // Prepare the barcode reader with maximum quality settings
            // -----------------------------------------------------------------
            BaseDecodeType decodeType = DecodeType.AllSupportedTypes;
            using (var reader = new BarCodeReader(tempImagePath, decodeType))
            {
                // Apply maximum quality and allow reading of imperfect barcodes
                reader.QualitySettings = QualitySettings.MaxQuality;
                reader.QualitySettings.AllowIncorrectBarcodes = true;

                // Read all barcodes from the image
                BarCodeResult[] results = reader.ReadBarCodes();

                // Collect decoding information for JSON serialization
                var outputList = new List<BarcodeInfo>();
                if (results != null)
                {
                    foreach (BarCodeResult result in results)
                    {
                        outputList.Add(new BarcodeInfo
                        {
                            CodeText = result.CodeText,
                            ReadingQuality = result.ReadingQuality
                        });
                    }
                }

                // Serialize the results to formatted JSON and write to console
                string json = JsonSerializer.Serialize(outputList, new JsonSerializerOptions { WriteIndented = true });
                Console.WriteLine(json);
            }
        }
        finally
        {
            // -----------------------------------------------------------------
            // Clean up the temporary barcode image file
            // -----------------------------------------------------------------
            if (File.Exists(tempImagePath))
            {
                try { File.Delete(tempImagePath); } catch { }
            }
        }
    }

    /// <summary>
    /// Simple DTO for JSON output containing barcode text and its reading quality.
    /// </summary>
    class BarcodeInfo
    {
        public string CodeText { get; set; }
        public double ReadingQuality { get; set; }
    }
}