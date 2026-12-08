// Title: Extract DataMatrix Code Bytes and Save to Binary File
// Description: Loads a DataMatrix image, decodes it, retrieves the raw code bytes, and writes them to a binary file.
// Category-Description: This example demonstrates barcode recognition using Aspose.BarCode, focusing on extracting raw code bytes from a decoded DataMatrix symbol. It showcases the BarCodeReader and BarCodeResult classes, typical for scenarios where low‑level barcode data is needed for further processing or storage. Developers working with barcode scanning, data extraction, or custom binary handling will find this pattern useful.
// Prompt: Load the DataMatrix PNG from a supplied local file, retrieve result.CodeBytes, write bytes to binary44.bin.
// Tags: datamatrix, barcode, decode, codebytes, binary, aspose.barcode, barcodereader, barcoderesult

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates how to read a DataMatrix barcode from an image file,
/// extract its raw code bytes, and save them to a binary file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode decoding and binary output.
    /// </summary>
    static void Main()
    {
        // Define input (DataMatrix PNG) and output (binary file) paths.
        string inputPath = "datamatrix.png";
        string outputPath = "binary44.bin";

        // Verify that the input file exists before attempting to read it.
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

            // If no barcodes were detected, inform the user and exit.
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Retrieve the raw code bytes from the first detected barcode.
            byte[] codeBytes = results[0].CodeBytes;

            // Ensure that code bytes were actually returned.
            if (codeBytes == null || codeBytes.Length == 0)
            {
                Console.WriteLine("No code bytes found.");
                return;
            }

            // Write the extracted bytes to the specified binary file.
            File.WriteAllBytes(outputPath, codeBytes);
            Console.WriteLine($"Code bytes written to {outputPath}");
        }
    }
}