// Title: Read PDF417 barcode from PNG stream and output decoded text as JSON
// Description: Demonstrates generating a PDF417 barcode, reading it from an in‑memory PNG stream, and serializing the decoded CodeText values to JSON.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and common API classes such as EncodeTypes, DecodeType, and BarCodeResult. Typical scenarios include automated barcode processing pipelines where images are handled in memory and results are exported in formats like JSON for downstream systems.
// Prompt: Read a supplied PNG stream, set BarCodeReadType to DecodeType.Pdf417 with Timeout=6000 ms, and save decoded CodeText values to JSON.
// Tags: pdf417, barcode, decode, json, aspose.barcode, generation, recognition, png, stream

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a PDF417 barcode, reads it from a memory stream,
/// and writes the decoded text values to JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, decodes it, and outputs JSON.
    /// </summary>
    static void Main()
    {
        // The text that will be encoded into the PDF417 barcode.
        const string sampleText = "Hello Aspose PDF417";

        // Create a BarcodeGenerator for PDF417 with the sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, sampleText))
        {
            // Optional: adjust the module size (X dimension) for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Store the generated barcode image in a memory stream as PNG.
            using (var barcodeStream = new MemoryStream())
            {
                generator.Save(barcodeStream, BarCodeImageFormat.Png);
                // Reset stream position to the beginning before reading.
                barcodeStream.Position = 0;

                // Initialize a BarCodeReader to decode PDF417 from the PNG stream.
                using (var reader = new BarCodeReader(barcodeStream, DecodeType.Pdf417))
                {
                    // Explicitly set the read type to PDF417 and configure a timeout of 6000 ms.
                    reader.SetBarCodeReadType(DecodeType.Pdf417);
                    reader.Timeout = 6000; // milliseconds

                    var decodedTexts = new List<string>();

                    try
                    {
                        // Perform the recognition and collect all decoded results.
                        BarCodeResult[] results = reader.ReadBarCodes();
                        foreach (BarCodeResult result in results)
                        {
                            decodedTexts.Add(result.CodeText);
                        }
                    }
                    catch (RecognitionAbortedException ex)
                    {
                        // Handle timeout or abort scenarios gracefully.
                        Console.WriteLine($"Recognition aborted after timeout: {ex.Message}");
                    }

                    // Serialize the list of decoded texts to JSON and write to console.
                    string json = JsonSerializer.Serialize(decodedTexts);
                    Console.WriteLine(json);
                }
            }
        }
    }
}