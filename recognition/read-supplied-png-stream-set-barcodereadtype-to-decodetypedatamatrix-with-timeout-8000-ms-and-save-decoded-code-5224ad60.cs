// Title: DataMatrix barcode generation, reading, and JSON export
// Description: Generates a DataMatrix barcode, reads it from a PNG stream using Aspose.BarCode, and writes the decoded text values to a JSON file.
// Category-Description: This example demonstrates core Aspose.BarCode operations: barcode generation with BarcodeGenerator, barcode recognition with BarCodeReader, and result handling. It covers typical scenarios where developers need to encode data into a barcode, decode it from image streams, configure read types and timeouts, and export the extracted information for downstream processing such as logging or data exchange. The example uses key API classes like BarcodeGenerator, BarCodeReader, DecodeType, and BarCodeResult, making it a useful reference for building barcode‑centric applications.
// Prompt: Read a supplied PNG stream, set BarCodeReadType to DecodeType.DataMatrix with Timeout=8000 ms, and save decoded CodeText values to JSON.
// Tags: datamatrix, barcode, generation, recognition, json, aspose.barcode, stream, decode, timeout

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a DataMatrix barcode, reading it from a memory stream,
/// and exporting the decoded text values to a JSON file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, decodes it, and writes results to JSON.
    /// </summary>
    static void Main()
    {
        // Create a memory stream to hold the generated PNG barcode image
        using (var barcodeStream = new MemoryStream())
        {
            // Generate a DataMatrix barcode with the text "Sample" and save it to the stream
            using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample"))
            {
                generator.Save(barcodeStream, BarCodeImageFormat.Png);
            }

            // Reset stream position to the beginning for reading
            barcodeStream.Position = 0;

            // Prepare a list to collect decoded CodeText values
            List<string> codeTexts = new List<string>();

            // Initialize the barcode reader for DataMatrix decoding
            using (var reader = new BarCodeReader(barcodeStream, DecodeType.DataMatrix))
            {
                // Explicitly set the read type and timeout as required
                reader.SetBarCodeReadType(DecodeType.DataMatrix);
                reader.Timeout = 8000;

                try
                {
                    // Perform the recognition and collect results
                    BarCodeResult[] results = reader.ReadBarCodes();
                    foreach (BarCodeResult result in results)
                    {
                        codeTexts.Add(result.CodeText);
                    }
                }
                catch (RecognitionAbortedException ex)
                {
                    // Log any timeout or abort information
                    Console.WriteLine($"Recognition aborted after {ex.ExecutionTime} ms: {ex.Message}");
                }
            }

            // Serialize the list of decoded texts to formatted JSON
            string json = JsonSerializer.Serialize(codeTexts, new JsonSerializerOptions { WriteIndented = true });

            // Determine output file path in the current working directory
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "decoded.json");

            // Write the JSON content to the file
            File.WriteAllText(outputPath, json);

            // Inform the user where the output was saved
            Console.WriteLine($"Decoded CodeText values saved to: {outputPath}");
        }
    }
}