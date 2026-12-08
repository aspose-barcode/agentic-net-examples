// Title: Extract raw CodeBytes from barcodes in a PNG and save as binary files
// Description: This example reads a PNG image, detects all barcodes, extracts the raw CodeBytes array for each barcode, and writes the bytes to separate binary files.
// Category-Description: Demonstrates barcode recognition and raw data extraction using Aspose.BarCode. The example utilizes BarCodeReader, DecodeType, and BarCodeResult classes to locate barcodes, retrieve their underlying byte representation, and persist it. Ideal for developers needing to process barcode payloads directly, such as for custom decoding, data archiving, or integration with downstream binary protocols.
// Prompt: Read a PNG image, extract each CodeBytes array, and write the raw bytes to a binary file.
// Tags: barcode, extraction, binary, aspose.barcode, barcodereader, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates how to read a PNG image, detect barcodes, extract their raw CodeBytes,
/// and write each byte array to a separate binary file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Accepts an optional file path argument; otherwise uses "sample.png".
    /// </summary>
    /// <param name="args">Command‑line arguments where the first argument can be the input image path.</param>
    static void Main(string[] args)
    {
        // Determine input file path (use first argument if provided, else default to "sample.png").
        string inputPath = args.Length > 0 ? args[0] : "sample.png";

        // Verify that the input file exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Create a unique temporary directory to store the extracted binary files.
        string outputDir = Path.Combine(Path.GetTempPath(), "BarCodeExtract_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Configure the reader to attempt decoding all supported barcode types.
        BaseDecodeType decodeType = DecodeType.AllSupportedTypes;

        // Initialize the barcode reader with the image and decode type.
        using (BarCodeReader reader = new BarCodeReader(inputPath, decodeType))
        {
            int index = 0; // Counter for naming output files.

            // Iterate over each detected barcode result.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Retrieve the raw byte array representing the barcode's encoded data.
                byte[] bytes = result.CodeBytes;

                if (bytes != null && bytes.Length > 0)
                {
                    // Build the output file path and write the raw bytes.
                    string outFile = Path.Combine(outputDir, $"barcode_{index}.bin");
                    File.WriteAllBytes(outFile, bytes);
                    Console.WriteLine($"Extracted bytes written to: {outFile}");
                }
                else
                {
                    // Inform the user when a barcode does not expose CodeBytes.
                    Console.WriteLine($"No CodeBytes for barcode at index {index}.");
                }

                index++;
            }
        }

        Console.WriteLine("Processing completed.");
    }
}