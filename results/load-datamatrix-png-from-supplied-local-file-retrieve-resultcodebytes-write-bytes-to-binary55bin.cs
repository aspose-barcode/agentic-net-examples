// Title: Read DataMatrix barcode from PNG and save raw bytes to binary file
// Description: Demonstrates loading a DataMatrix image, extracting the raw code bytes, and writing them to a binary file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to use BarCodeReader and BarCodeResult to decode DataMatrix symbols. Typical scenarios include extracting embedded data for further processing or storage. Developers often need to read barcode images, obtain raw byte payloads, and handle them programmatically.
// Prompt: Load the DataMatrix PNG from a supplied local file, retrieve result.CodeBytes, write bytes to binary55.bin.
// Tags: datamatrix, barcode, read, binary, aspose.barcode, file-io

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a DataMatrix barcode from a PNG file,
/// extracts the raw code bytes, and writes them to a binary file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Accepts an optional command‑line argument specifying the input image path.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the input file path.</param>
    static void Main(string[] args)
    {
        // Determine input and output file paths
        string inputPath = args.Length > 0 ? args[0] : "datamatrix.png";
        string outputPath = "binary55.bin";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Initialize the barcode reader for DataMatrix symbology
            using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.DataMatrix))
            {
                // Attempt to read all barcodes present in the image
                BarCodeResult[] results = reader.ReadBarCodes();

                // Ensure at least one barcode was detected
                if (results.Length == 0)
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

                // Write the extracted bytes to the specified binary file
                File.WriteAllBytes(outputPath, codeBytes);
                Console.WriteLine($"Code bytes written to {outputPath} ({codeBytes.Length} bytes).");
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing
            Console.WriteLine($"Error processing barcode: {ex.Message}");
        }
    }
}