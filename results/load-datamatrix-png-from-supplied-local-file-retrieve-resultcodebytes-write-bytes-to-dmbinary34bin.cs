// Title: Extract DataMatrix binary payload from PNG and save to file
// Description: Loads a PNG image containing a DataMatrix barcode, decodes it, retrieves the raw code bytes, and writes them to a binary file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition for DataMatrix symbology. Shows how to use BarCodeReader with DecodeType.DataMatrix, iterate over BarCodeResult, access CodeBytes, and persist the payload. Useful for developers needing to extract embedded binary data from DataMatrix codes, such as product serialization or secure data transfer.
// Prompt: Load the DataMatrix PNG from a supplied local file, retrieve result.CodeBytes, write bytes to dmbinary34.bin.
// Tags: datamatrix, barcode, decode, binary, file, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a DataMatrix barcode from a PNG file,
/// extracts its raw byte payload, and writes the payload to a binary file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional argument for the input image path.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the input PNG path.</param>
    static void Main(string[] args)
    {
        // Determine input and output file paths.
        string inputPath = args.Length > 0 ? args[0] : "datamatrix.png";
        string outputPath = "dmbinary34.bin";

        // Verify that the input file exists before attempting to read.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize the barcode reader for DataMatrix symbology.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.DataMatrix))
        {
            bool found = false;

            // Iterate through all detected barcodes (normally just one).
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Retrieve the raw bytes encoded in the DataMatrix barcode.
                byte[] bytes = result.CodeBytes;

                try
                {
                    // Write the extracted bytes to the specified binary file.
                    File.WriteAllBytes(outputPath, bytes);
                    Console.WriteLine($"Extracted {bytes.Length} bytes to {outputPath}");
                }
                catch (Exception ex)
                {
                    // Report any I/O errors that occur during file writing.
                    Console.WriteLine($"Failed to write output file: {ex.Message}");
                }

                found = true;
                // Only process the first barcode; exit the loop.
                break;
            }

            // Inform the user if no DataMatrix barcode was detected.
            if (!found)
            {
                Console.WriteLine("No DataMatrix barcode detected in the image.");
            }
        }
    }
}