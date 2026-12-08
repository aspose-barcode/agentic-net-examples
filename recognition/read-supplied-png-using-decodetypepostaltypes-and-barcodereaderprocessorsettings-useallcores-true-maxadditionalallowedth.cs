// Title: Decode Postal Barcodes from PNG and Save Results to Text File
// Description: Demonstrates how to read a PNG image containing postal barcode symbologies using Aspose.BarCode's BarCodeReader with multithreaded processing, and write the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with DecodeType.PostalTypes and ProcessorSettings for high‑performance decoding. It shows typical steps such as configuring multithreading, loading an image, extracting barcode text, and persisting results—common tasks for developers handling bulk postal barcode processing.
// Prompt: Read a supplied PNG using DecodeType.PostalTypes and BarCodeReader.ProcessorSettings (UseAllCores=true, MaxAdditionalAllowedThreads=5); save decoded text to a local file.
// Tags: postal barcode, decode, multithreading, aspose.barcode, barcodereader, png, text file

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program that reads a PNG image, decodes postal barcodes using Aspose.BarCode,
/// and writes the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Configures processor settings, reads barcodes, and saves results.
    /// </summary>
    static void Main()
    {
        // Input PNG containing postal barcodes and output text file paths
        string inputPath = "input.png";
        string outputPath = "decoded.txt";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Configure multithreaded processing for the BarCodeReader
        BarCodeReader.ProcessorSettings.UseAllCores = true;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 5;

        // Set the decode type to include all postal barcode symbologies
        BaseDecodeType decodeType = DecodeType.PostalTypes;

        // Initialize the reader with the image file and specified decode type
        using (BarCodeReader reader = new BarCodeReader(inputPath, decodeType))
        {
            // Perform barcode detection and decoding
            BarCodeResult[] results = reader.ReadBarCodes();

            // Handle case where no barcodes are found
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcodes detected.");
                return;
            }

            // Write each decoded barcode text to the output file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine(result.CodeText);
                }
            }

            Console.WriteLine($"Decoded {results.Length} barcode(s). Output written to {outputPath}");
        }
    }
}