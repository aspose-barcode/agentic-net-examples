// Title: Extract DataMatrix barcode bytes from PNG and save to binary file
// Description: Demonstrates loading a DataMatrix image, decoding it with Aspose.BarCode, and writing the raw byte payload to a binary file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the use of BarCodeReader and DecodeType to read DataMatrix symbology. Typical use cases include extracting embedded data from scanned images for further processing or storage. Developers often need to retrieve raw CodeBytes for custom handling, making this pattern a common reference in barcode decoding tutorials.
// Prompt: Load the DataMatrix PNG from a supplied local file, retrieve result.CodeBytes, write bytes to binary.bin.
// Tags: datamatrix, barcode, decoding, codebytes, binary, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a DataMatrix barcode from an image file,
/// extracts its raw byte data, and writes that data to a binary file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional file path argument; defaults to "datamatrix.png".
    /// </summary>
    /// <param name="args">Command‑line arguments.</param>
    static void Main(string[] args)
    {
        // Determine input image path (use first argument if provided)
        string inputPath = args.Length > 0 ? args[0] : "datamatrix.png";

        // Verify that the specified file exists
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Initialize the barcode reader for DataMatrix symbology
        using (var reader = new BarCodeReader(inputPath, DecodeType.DataMatrix))
        {
            // Attempt to read all barcodes in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // Ensure at least one barcode was detected
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcode detected in the image.");
                return;
            }

            // Retrieve the raw byte payload from the first detected barcode
            byte[] codeBytes = results[0].CodeBytes;

            // Validate that the barcode contains byte data
            if (codeBytes == null || codeBytes.Length == 0)
            {
                Console.WriteLine("Barcode detected but contains no byte data.");
                return;
            }

            // Write the extracted bytes to a binary file
            string outputPath = "binary.bin";
            File.WriteAllBytes(outputPath, codeBytes);
            Console.WriteLine($"Extracted {codeBytes.Length} bytes to {outputPath}");
        }
    }
}