// Title: Reassemble ASCII Text from MaxiCode Structured Append Sequence
// Description: Demonstrates encoding multiple text segments into MaxiCode barcodes using structured append, reading them back, and reassembling the original message.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, focusing on structured append operations for MaxiCode symbology. It showcases the use of BarcodeGenerator, BarCodeReader, and related parameter classes to create segmented barcodes, extract metadata, and reconstruct the original payload. Developers working with multi-part barcode data, such as shipping labels or inventory tags, can use this pattern to reliably encode and decode ordered segments.
// Prompt: Reassemble ASCII text from a supplied complete MaxiCode append sequence using its ordered segment IDs and matching counts, then save the payload locally.
// Tags: maxicode, structured-append, barcode-generation, barcode-recognition, text-reassembly, png, file-io

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that creates a MaxiCode structured append sequence,
/// reads the generated barcodes, reassembles the original text, and saves it to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates segmented MaxiCode barcodes,
    /// extracts their structured append metadata, validates the sequence,
    /// reassembles the payload, and writes it to a local text file.
    /// </summary>
    static void Main()
    {
        // Define the text segments that will be encoded as separate MaxiCode barcodes.
        string[] segments = new[] { "Hello ", "World", "!" };
        int totalCount = segments.Length;

        // Create a unique temporary folder to store the generated barcode images.
        string tempFolder = Path.Combine(Path.GetTempPath(), "MaxiCodeAppend_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate a barcode for each segment, embedding structured append metadata.
        for (int i = 0; i < totalCount; i++)
        {
            int segmentId = i + 1; // Structured append IDs are 1‑based.
            string text = segments[i];

            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.MaxiCode, text))
            {
                // Optional: set the module size for better image clarity.
                generator.Parameters.Barcode.XDimension.Pixels = 10;

                // Configure structured append: total number of barcodes and the current barcode ID.
                generator.Parameters.Barcode.MaxiCode.StructuredAppendModeBarcodesCount = totalCount;
                generator.Parameters.Barcode.MaxiCode.StructuredAppendModeBarcodeId = segmentId;

                // Save the barcode image to the temporary folder.
                string filePath = Path.Combine(tempFolder, $"segment_{segmentId}.png");
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
        }

        // Dictionary to map barcode IDs to their decoded text.
        Dictionary<int, string> segmentTexts = new Dictionary<int, string>();
        int expectedCount = 0;

        // Read each generated barcode image and extract the structured append information.
        string[] files = Directory.GetFiles(tempFolder, "*.png");
        foreach (string file in files)
        {
            using (BarCodeReader reader = new BarCodeReader(file, DecodeType.MaxiCode))
            {
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Retrieve the structured append metadata from the decoded result.
                    int barcodeId = result.Extended.MaxiCode.StructuredAppendModeBarcodeId;
                    int barcodesCount = result.Extended.MaxiCode.StructuredAppendModeBarcodesCount;

                    // Store the expected total count from the first barcode (all should match).
                    if (expectedCount == 0)
                        expectedCount = barcodesCount;

                    // Save the decoded text using the barcode ID as the key.
                    segmentTexts[barcodeId] = result.CodeText;
                }
            }
        }

        // Verify that the decoded sequence matches the original expectations.
        if (expectedCount != totalCount || segmentTexts.Count != totalCount)
        {
            Console.WriteLine("Error: Incomplete or mismatched structured append sequence.");
            return;
        }

        // Reassemble the full payload in the correct order based on segment IDs.
        List<string> orderedTexts = new List<string>();
        for (int id = 1; id <= totalCount; id++)
        {
            if (!segmentTexts.TryGetValue(id, out string part))
            {
                Console.WriteLine($"Error: Missing segment ID {id}.");
                return;
            }
            orderedTexts.Add(part);
        }
        string fullPayload = string.Concat(orderedTexts);

        // Write the reassembled payload to a text file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "payload.txt");
        File.WriteAllText(outputPath, fullPayload);
        Console.WriteLine($"Reassembled payload saved to: {outputPath}");
    }
}