// Title: Batch decode Postnet barcodes from memory streams and export to JSON
// Description: Demonstrates generating Postnet barcodes, decoding them in a batch, and persisting the results to a JSON file (as a placeholder for a database).
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows how to use BarcodeGenerator to create barcodes, BarCodeReader with a specific DecodeType to read them, and how to handle multiple streams efficiently. Developers working with bulk barcode processing, data import pipelines, or inventory systems often need to generate, decode, and store barcode data programmatically; this snippet illustrates the core API classes (BarcodeGenerator, BarCodeReader, BarCodeResult) and typical workflow.
// Prompt: Perform batch decoding of Postnet barcodes from a list of image streams and store results in a database.
// Tags: postnet, barcode, batch decoding, json, aspnet, aspose.barcode, generation, recognition, data export

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates batch generation and decoding of Postnet barcodes,
/// then writes the decoded information to a JSON file (simulating database storage).
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates sample Postnet barcodes,
    /// decodes them, and persists the results.
    /// </summary>
    static void Main()
    {
        // Define a set of sample Postnet code texts to encode.
        List<string> codeTexts = new List<string>
        {
            "12345",
            "67890",
            "24680",
            "13579",
            "00000"
        };

        // Generate barcode images and store each in a memory stream.
        List<MemoryStream> barcodeStreams = new List<MemoryStream>();
        int index = 0;
        foreach (string text in codeTexts)
        {
            var stream = new MemoryStream();
            using (var generator = new BarcodeGenerator(EncodeTypes.Postnet, text))
            {
                // Optional visual settings for better readability.
                generator.Parameters.Barcode.XDimension.Pixels = 4f;
                generator.Parameters.Barcode.BarHeight.Pixels = 30f;

                // Save the generated barcode as PNG into the stream.
                generator.Save(stream, BarCodeImageFormat.Png);
            }
            // Reset stream position for subsequent reading.
            stream.Position = 0;
            barcodeStreams.Add(stream);
            index++;
        }

        // Decode each barcode stream and collect results.
        List<DecodedResult> results = new List<DecodedResult>();
        for (int i = 0; i < barcodeStreams.Count; i++)
        {
            MemoryStream ms = barcodeStreams[i];
            try
            {
                using (var reader = new BarCodeReader(ms, DecodeType.Postnet))
                {
                    // Use high‑performance quality settings for faster batch processing.
                    reader.QualitySettings = QualitySettings.HighPerformance;

                    BarCodeResult[] readResults = reader.ReadBarCodes();
                    foreach (BarCodeResult result in readResults)
                    {
                        results.Add(new DecodedResult
                        {
                            Index = i,
                            CodeText = result.CodeText,
                            CodeTypeName = result.CodeTypeName,
                            ReadingQuality = result.ReadingQuality
                        });
                    }
                }
            }
            catch (ArgumentException ex)
            {
                // Log and skip streams that cannot be processed.
                Console.WriteLine($"Skipping stream {i}: {ex.Message}");
            }
        }

        // Serialize the decoded results to JSON (acting as a stand‑in for a database).
        string outputPath = Path.Combine(Path.GetTempPath(), "PostnetResults.json");
        string json = JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(outputPath, json);
        Console.WriteLine($"Decoded results written to: {outputPath}");

        // Release all memory streams.
        foreach (var ms in barcodeStreams)
        {
            ms.Dispose();
        }

        // Note: In a real application, results would be inserted into a database
        // using appropriate data access libraries (e.g., SQLite, SQL Server, etc.).
    }

    // Simple DTO to hold decoded barcode information.
    class DecodedResult
    {
        public int Index { get; set; }
        public string CodeText { get; set; }
        public string CodeTypeName { get; set; }
        public double ReadingQuality { get; set; }
    }
}