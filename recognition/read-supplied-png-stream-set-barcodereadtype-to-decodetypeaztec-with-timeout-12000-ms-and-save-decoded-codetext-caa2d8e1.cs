// Title: Aztec Barcode Generation, Decoding, and JSON Export
// Description: This example generates an Aztec barcode, decodes it from a PNG stream, and writes the extracted CodeText values to a JSON file.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition APIs. It shows how to use BarcodeGenerator to create a barcode, BarCodeReader to decode specific symbologies (Aztec in this case), and how to handle recognition settings such as timeout. Typical use cases include automated barcode processing pipelines, data extraction for inventory systems, and exporting results to common formats like JSON.
// Prompt: Read a supplied PNG stream, set BarCodeReadType to DecodeType.Aztec with Timeout=12000 ms, and save decoded CodeText values to JSON.
// Tags: aztec, barcode, generation, recognition, json, aspose.barcode, decode, export

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating an Aztec barcode, decoding it, and exporting the decoded text to JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a barcode, reads it, and saves decoded text to output.json.
    /// </summary>
    static void Main()
    {
        // Generate a sample Aztec barcode and store it in a memory stream
        using (var barcodeStream = new MemoryStream())
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Aztec, "SampleAztec"))
            {
                // Optional: configure Aztec symbol mode for full-range encoding
                generator.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.FullRange;
                // Save the generated barcode as PNG into the memory stream
                generator.Save(barcodeStream, BarCodeImageFormat.Png);
            }

            // Reset stream position to the beginning for reading
            barcodeStream.Position = 0;

            // Initialize the barcode reader with the PNG stream
            using (var reader = new BarCodeReader(barcodeStream))
            {
                // Restrict decoding to Aztec symbology and set a 12‑second timeout
                reader.SetBarCodeReadType(DecodeType.Aztec);
                reader.Timeout = 12000; // milliseconds

                try
                {
                    // Perform the recognition and collect results
                    BarCodeResult[] results = reader.ReadBarCodes();
                    var codeTexts = new List<string>();

                    // Extract the CodeText from each recognized barcode
                    foreach (var result in results)
                    {
                        codeTexts.Add(result.CodeText);
                    }

                    // Serialize the list of CodeText values to formatted JSON
                    string json = JsonSerializer.Serialize(
                        codeTexts,
                        new JsonSerializerOptions { WriteIndented = true });

                    // Write the JSON output to a file
                    File.WriteAllText("output.json", json);
                    Console.WriteLine("Decoded CodeText values saved to output.json");
                }
                catch (RecognitionAbortedException ex)
                {
                    // Handle timeout or abort scenarios
                    Console.WriteLine($"Recognition aborted after {ex.ExecutionTime} ms");
                }
            }
        }
    }
}