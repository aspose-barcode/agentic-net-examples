// Title: Decode QR Code from PNG and Export Results to JSON
// Description: The example reads a PNG image containing QR barcodes, decodes them using Aspose.BarCode, and writes the extracted code texts and types to a JSON file.
// Category-Description: This sample belongs to the Aspose.BarCode barcode recognition category. It demonstrates how to use the BarCodeReader class with a specific BaseDecodeType (DecodeType.QR) to extract information from images. Typical use cases include processing scanned documents, mobile captures, or any image source where QR codes need to be read and the data persisted. Developers often need to configure timeouts, handle recognition exceptions, and serialize results for downstream processing.
// Prompt: Read a supplied PNG stream, set BarCodeReadType to DecodeType.QR with Timeout=4000 ms, and save decoded CodeText values to JSON.
// Tags: qr, barcode, decode, json, aspose.barcode, barcoderecognition

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading QR barcodes from a PNG file and saving the decoded information to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads the input image, decodes QR codes, and writes results to JSON.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths.
        string inputPath = "input.png";
        string outputPath = "output.json";

        // Verify that the input file exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Prepare a collection to hold decoded barcode information.
        var decodedResults = new List<object>();

        // Specify that only QR codes should be decoded.
        BaseDecodeType decodeType = DecodeType.QR;

        // Open the PNG file as a read‑only stream.
        using (FileStream fileStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            // Initialize the barcode reader with the stream and the desired decode type.
            using (BarCodeReader reader = new BarCodeReader(fileStream, decodeType))
            {
                // Set a timeout of 4000 milliseconds for the recognition process.
                reader.Timeout = 4000; // milliseconds

                try
                {
                    // Iterate over all detected barcodes in the image.
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        // Store each result as an anonymous object with relevant properties.
                        decodedResults.Add(new
                        {
                            CodeText = result.CodeText,
                            CodeTypeName = result.CodeTypeName
                        });
                    }
                }
                catch (RecognitionAbortedException ex)
                {
                    // Handle cases where recognition is aborted due to timeout or other issues.
                    Console.WriteLine($"Recognition aborted after timeout: {ex.Message}");
                }
            }
        }

        // Serialize the collection of results to a formatted JSON string.
        string json = JsonSerializer.Serialize(decodedResults, new JsonSerializerOptions { WriteIndented = true });

        // Write the JSON output to the specified file.
        using (StreamWriter writer = new StreamWriter(outputPath, false))
        {
            writer.Write(json);
        }

        // Inform the user that the operation completed successfully.
        Console.WriteLine($"Decoded results saved to {outputPath}");
    }
}