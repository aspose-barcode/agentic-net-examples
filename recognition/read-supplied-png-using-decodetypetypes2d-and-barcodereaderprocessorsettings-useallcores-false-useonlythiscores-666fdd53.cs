// Title: Decode 2D Barcodes from PNG using Aspose.BarCode with custom processor settings
// Description: This example reads a PNG image, decodes any 2D barcodes using Aspose.BarCode, and saves the extracted text to a local file.
// Category-Description: Demonstrates barcode recognition with Aspose.BarCode's BarCodeReader. It shows how to configure ProcessorSettings for multi‑core control, select a specific DecodeType (Types2D), and handle the results. Developers working on image‑based barcode scanning, batch processing, or performance‑tuned applications will find this pattern useful.
// Prompt: Read a supplied PNG using DecodeType.Types2D and BarCodeReader.ProcessorSettings (UseAllCores=false, UseOnlyThisCoresCount=2); save decoded text to a local file.
// Tags: 2d barcode, decode, png, aspose.barcode, barcodereader, processor settings, file output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that decodes 2D barcodes from a PNG file using Aspose.BarCode
/// and writes the extracted text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads the input image, configures the barcode processor,
    /// decodes barcodes, and writes the results to an output text file.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths
        string inputPath = "sample.png";
        string outputPath = "decoded.txt";

        // Verify that the input PNG exists before attempting to read it
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Configure processor settings: disable automatic core usage and limit to two cores
        BarCodeReader.ProcessorSettings.UseAllCores = false;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 2;

        // Specify that we want to decode only 2D barcode types
        BaseDecodeType decodeType = DecodeType.Types2D;

        // Create a BarCodeReader for the specified image and decode type
        using (BarCodeReader reader = new BarCodeReader(inputPath, decodeType))
        {
            // Perform the barcode detection and decoding
            BarCodeResult[] results = reader.ReadBarCodes();

            // Handle case where no barcodes were found
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcodes detected.");
                return;
            }

            // Collect decoded text from each result
            string[] texts = new string[results.Length];
            for (int i = 0; i < results.Length; i++)
            {
                texts[i] = results[i].CodeText ?? string.Empty;
                Console.WriteLine($"{results[i].CodeTypeName}: {results[i].CodeText}");
            }

            // Write the decoded texts to the output file
            try
            {
                File.WriteAllLines(outputPath, texts);
                Console.WriteLine($"Decoded text saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write output file: {ex.Message}");
            }
        }
    }
}