// Title: Read QR Code from PNG and Export Results to JSON
// Description: Generates a QR code image, loads it as a bitmap, reads the QR code using BarCodeReader, and saves the decoded information to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, demonstrating how to create a barcode with BarcodeGenerator, load it as a Bitmap, configure BarCodeReader with a specific DecodeType, and extract barcode details. Developers commonly use these APIs to automate barcode processing, integrate scanning functionality, and serialize results for downstream systems.
// Prompt: Create BarCodeReader with Bitmap loaded from PNG, set DecodeType to QR, read barcodes, save JSON.
// Tags: qr, barcode, read, png, json, aspose.barcode, generation, recognition

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a QR code, reading it from a PNG bitmap, and exporting the decoded data to JSON using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR code image, reads it, and writes results to a JSON file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the generated PNG image and the JSON output
        string imagePath = Path.Combine(tempFolder, "qr.png");
        string jsonPath = Path.Combine(tempFolder, "result.json");

        // Generate a QR code image and save it as PNG
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Hello World"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Load the PNG image into a Bitmap object for recognition
        using (Bitmap bitmap = new Bitmap(imagePath))
        {
            // Specify that only QR codes should be decoded
            BaseDecodeType decodeType = DecodeType.QR;

            // Initialize the barcode reader with the bitmap source and decode type
            using (BarCodeReader reader = new BarCodeReader(bitmap, decodeType))
            {
                // Perform the barcode reading operation
                BarCodeResult[] results = reader.ReadBarCodes();

                // Convert the raw results into a serializable list
                var list = new List<BarcodeInfo>();
                foreach (BarCodeResult result in results)
                {
                    var rect = result.Region.Rectangle;
                    var info = new BarcodeInfo
                    {
                        CodeText = result.CodeText,
                        CodeTypeName = result.CodeTypeName,
                        ReadingQuality = result.ReadingQuality,
                        X = rect.X,
                        Y = rect.Y,
                        Width = rect.Width,
                        Height = rect.Height,
                        Angle = result.Region.Angle
                    };
                    list.Add(info);
                }

                // Serialize the list to formatted JSON and write it to disk
                string json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(jsonPath, json);
                Console.WriteLine($"JSON saved to: {jsonPath}");
            }
        }
    }

    // Simple DTO for JSON serialization of barcode details
    private class BarcodeInfo
    {
        public string CodeText { get; set; }
        public string CodeTypeName { get; set; }
        public double ReadingQuality { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public double Angle { get; set; }
    }
}