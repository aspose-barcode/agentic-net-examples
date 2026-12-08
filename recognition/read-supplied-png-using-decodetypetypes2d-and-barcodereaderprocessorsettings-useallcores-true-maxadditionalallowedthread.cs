// Title: Decode 2D Barcodes from PNG and Save Text to File
// Description: Demonstrates reading a PNG image, decoding 2‑D barcodes using Aspose.BarCode, and writing the extracted text to a local file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to use BarCodeReader with ProcessorSettings for multithreaded decoding. It covers typical scenarios such as batch processing of images, extracting data from QR codes or DataMatrix symbols, and persisting results. Developers often need to configure threading, select specific decode types, and handle output files when integrating barcode scanning into automated workflows.
// Prompt: Read a supplied PNG using DecodeType.Types2D and BarCodeReader.ProcessorSettings (UseAllCores=true, MaxAdditionalAllowedThreads=5); save decoded text to a local file.
// Tags: barcode,2d,decode,read,write,file,aspose.barcode,processorsettings

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a PNG image, decodes any 2‑D barcodes it contains,
/// and writes the decoded text values to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input image and output text file paths
        string inputImagePath = "input.png";
        string outputTextPath = "decoded.txt";

        // Verify that the input image exists before attempting to read it
        if (!File.Exists(inputImagePath))
        {
            Console.WriteLine($"Input file not found: {inputImagePath}");
            return;
        }

        // Configure multithreaded processor settings for optimal performance
        BarCodeReader.ProcessorSettings.UseAllCores = true;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 5;

        // Specify the decode type to target 2‑D barcodes (e.g., QR, DataMatrix)
        BaseDecodeType decodeType = DecodeType.Types2D;

        // Create a BarCodeReader instance for the specified image and decode type
        using (BarCodeReader reader = new BarCodeReader(inputImagePath, decodeType))
        {
            // Perform the barcode detection and decoding operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Handle the case where no barcodes are found
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcodes detected.");
                return;
            }

            // Collect decoded texts for all detected barcodes
            string[] decodedTexts = new string[results.Length];
            for (int i = 0; i < results.Length; i++)
            {
                decodedTexts[i] = results[i].CodeText;
                Console.WriteLine($"{results[i].CodeTypeName}: {results[i].CodeText}");
            }

            // Write the decoded texts to the output file, handling any I/O errors
            try
            {
                File.WriteAllLines(outputTextPath, decodedTexts);
                Console.WriteLine($"Decoded text saved to: {outputTextPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write output file: {ex.Message}");
            }
        }
    }
}