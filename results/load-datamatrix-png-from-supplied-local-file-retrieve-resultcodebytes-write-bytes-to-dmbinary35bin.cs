// Title: Extract DataMatrix barcode bytes and save to binary file
// Description: Demonstrates loading a DataMatrix PNG, decoding it with Aspose.BarCode, and writing the raw code bytes to a binary file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader with DecodeType.DataMatrix to obtain raw CodeBytes. Typical use cases include extracting encoded data for further processing or storage. Developers often need to read barcode images, retrieve binary payloads, and persist them, using classes like BarCodeReader, BarCodeResult, and DecodeType.
// Prompt: Load the DataMatrix PNG from a supplied local file, retrieve result.CodeBytes, write bytes to dmbinary35.bin.
// Tags: datamatrix, barcode, decode, binary, file, aspose.barcode, barcodereader, coderesult

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a DataMatrix barcode from a PNG file,
/// extracts its raw code bytes, and writes them to a binary file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths
        string inputPath = "datamatrix.png";
        string outputPath = "dmbinary35.bin";

        // Verify that the input image exists
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Specify the barcode type to decode (DataMatrix)
        BaseDecodeType decodeType = DecodeType.DataMatrix;

        // Create a BarCodeReader for the specified image and decode type
        using (BarCodeReader reader = new BarCodeReader(inputPath, decodeType))
        {
            // Read all barcodes found in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // Ensure at least one barcode was detected
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Retrieve the raw code bytes from the first result
            byte[] codeBytes = results[0].CodeBytes;

            // Validate that code bytes were actually extracted
            if (codeBytes == null || codeBytes.Length == 0)
            {
                Console.WriteLine("No code bytes found.");
                return;
            }

            // Write the extracted bytes to the output binary file
            File.WriteAllBytes(outputPath, codeBytes);
            Console.WriteLine($"Code bytes written to {outputPath}");
        }
    }
}