// Title: Extract DataMatrix barcode bytes and save to binary file
// Description: Loads a DataMatrix PNG image, decodes the barcode, retrieves the raw byte data, and writes it to a binary file.
// Category-Description: This example demonstrates Aspose.BarCode barcode recognition using BarCodeReader and DecodeType.DataMatrix. It shows how to load an image, detect a DataMatrix symbol, access the CodeBytes property of BarCodeResult, and persist the raw bytes. Developers working with barcode data extraction, custom encoding, or binary payload handling will find this pattern useful when integrating Aspose.BarCode into .NET applications.
// Prompt: Load the DataMatrix PNG from a supplied local file, retrieve result.CodeBytes, write bytes to binary76.bin.
// Tags: datamatrix, barcode, extraction, binary, aspose.barcode, codereader, decode

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates loading a DataMatrix PNG, extracting its raw byte payload, and saving it to a binary file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode detection and byte extraction.
    /// </summary>
    static void Main()
    {
        // Define input (PNG) and output (binary) file paths.
        string inputPath = "datamatrix.png";
        string outputPath = "binary76.bin";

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

            // Ensure at least one barcode was detected.
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Take the first detected barcode and retrieve its raw byte data.
            byte[] codeBytes = results[0].CodeBytes;

            // Validate that the barcode contains byte data.
            if (codeBytes == null || codeBytes.Length == 0)
            {
                Console.WriteLine("Detected barcode contains no byte data.");
                return;
            }

            // Write the extracted bytes to the specified binary file.
            try
            {
                File.WriteAllBytes(outputPath, codeBytes);
                Console.WriteLine($"Byte data written to {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write output file: {ex.Message}");
            }
        }
    }
}