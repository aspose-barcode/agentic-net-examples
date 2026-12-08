// Title: Read barcode from image byte array and output JSON metadata
// Description: Demonstrates generating a QR barcode, reading it from a byte array, and serializing the detected barcode information to JSON.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to create barcodes, BarCodeReader to decode them from image streams, and System.Text.Json for output. Developers working with barcode imaging often need to generate barcodes programmatically, read them from various sources (files, streams, byte arrays), and expose the results in a structured format such as JSON for downstream processing or APIs.
// Prompt: Read barcode information from a byte array representing an image and output JSON metadata.
// Tags: barcode, qr, read, json, aspose.barcode, generation, recognition, bytearray

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a QR barcode, reads it from a byte array,
/// and prints JSON metadata describing the detected barcode(s).
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes barcode generation, decoding, and JSON serialization.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // 1. Generate a sample QR barcode and capture its image as a byte array.
        // ------------------------------------------------------------
        byte[] imageBytes;
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "SampleText"))
        {
            // Set the module size (pixel dimension) for the QR code.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode to a memory stream in PNG format.
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                imageBytes = ms.ToArray(); // Extract the raw image bytes.
            }
        }

        // ------------------------------------------------------------
        // 2. Decode barcode information directly from the byte array.
        // ------------------------------------------------------------
        var results = new List<object>();
        using (var ms = new MemoryStream(imageBytes))
        {
            // Configure the reader to attempt decoding all supported barcode types.
            BaseDecodeType decodeType = DecodeType.AllSupportedTypes;

            using (var reader = new BarCodeReader(ms, decodeType))
            {
                // Iterate over each detected barcode.
                foreach (var result in reader.ReadBarCodes())
                {
                    var rect = result.Region.Rectangle;

                    // Build an anonymous object containing barcode metadata.
                    var meta = new
                    {
                        CodeText = result.CodeText,
                        CodeTypeName = result.CodeTypeName,
                        Region = new
                        {
                            X = rect.X,
                            Y = rect.Y,
                            Width = rect.Width,
                            Height = rect.Height,
                            Angle = result.Region.Angle
                        }
                    };

                    results.Add(meta);
                }
            }
        }

        // ------------------------------------------------------------
        // 3. Serialize the collected metadata to formatted JSON and output it.
        // ------------------------------------------------------------
        string json = JsonSerializer.Serialize(
            results,
            new JsonSerializerOptions { WriteIndented = true });

        Console.WriteLine(json);
    }
}