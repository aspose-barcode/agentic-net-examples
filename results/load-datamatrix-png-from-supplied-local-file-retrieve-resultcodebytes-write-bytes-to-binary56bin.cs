// Title: Extract DataMatrix Byte Payload to Binary File
// Description: Demonstrates loading a DataMatrix PNG, reading its raw byte payload, and saving it as a binary file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showing how to use BarCodeReader with DecodeType.DataMatrix to retrieve the raw CodeBytes from a scanned image. Typical use cases include extracting embedded binary data from DataMatrix symbols for further processing or storage. Developers often need to read barcode images, access the underlying byte array, and write it to a file or stream.
// Prompt: Load the DataMatrix PNG from a supplied local file, retrieve result.CodeBytes, write bytes to binary56.bin.
// Tags: datamatrix, barcode, extraction, codebytes, binary, aspose.barcode, barcodereader, decode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Reads a DataMatrix barcode from an image file, extracts its raw byte payload,
/// and writes the payload to a binary file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">
    /// Optional command‑line arguments. The first argument, if provided, is the path to the input PNG file.
    /// </param>
    static void Main(string[] args)
    {
        // Determine input and output file paths.
        string inputPath = args.Length > 0 ? args[0] : "datamatrix.png";
        string outputPath = "binary56.bin";

        // Verify that the input file exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize the barcode reader for DataMatrix symbology.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.DataMatrix))
        {
            // Attempt to read all barcodes present in the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Ensure at least one barcode was detected.
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Retrieve the raw byte array from the first detected barcode.
            byte[] codeBytes = results[0].CodeBytes;

            // Validate that the barcode actually contains byte data.
            if (codeBytes == null || codeBytes.Length == 0)
            {
                Console.WriteLine("Barcode does not contain byte data.");
                return;
            }

            // Write the extracted bytes to the specified binary file.
            File.WriteAllBytes(outputPath, codeBytes);
            Console.WriteLine($"Extracted {codeBytes.Length} bytes to {outputPath}");
        }
    }
}