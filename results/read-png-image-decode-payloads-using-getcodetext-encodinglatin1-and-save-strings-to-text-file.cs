// Title: Decode barcodes from PNG and save texts to file
// Description: Demonstrates reading a PNG image, extracting all supported barcode types, decoding their payloads using Latin-1 encoding, and writing the results to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showing how to use BarCodeReader with DecodeType.AllSupportedTypes to detect multiple symbologies, retrieve code text via GetCodeText(Encoding), and handle results. Developers often need to batch‑process images, extract data from various barcode formats, and store the decoded strings for further processing or reporting.
// Prompt: Read a PNG image, decode payloads using GetCodeText(Encoding.Latin1), and save the strings to a text file.
// Tags: barcode, decoding, png, latin1, text file, aspose.barcode, barcodereader, decodeall

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program that reads a PNG image, decodes all barcodes using Latin-1 encoding,
/// and writes the decoded texts to a specified output file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional command‑line arguments for input image path and output text file path.
    /// </summary>
    /// <param name="args">
    /// args[0] – input PNG file (default: "sample.png");
    /// args[1] – output text file (default: "decoded.txt").
    /// </param>
    static void Main(string[] args)
    {
        // Determine input and output paths, using defaults if arguments are missing.
        string inputPath = args.Length > 0 ? args[0] : "sample.png";
        string outputPath = args.Length > 1 ? args[1] : "decoded.txt";

        // Verify that the input image file exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input image not found: {inputPath}");
            return;
        }

        // Collection to hold decoded barcode texts.
        List<string> decodedTexts = new List<string>();

        try
        {
            // Initialize BarCodeReader to process all supported barcode types in the image.
            using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
            {
                // Iterate through each detected barcode result.
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Decode the barcode payload using Latin-1 encoding.
                    string text = result.GetCodeText(Encoding.Latin1);
                    decodedTexts.Add(text);
                }
            }
        }
        catch (BarCodeException ex)
        {
            // Handle errors specific to barcode processing.
            Console.WriteLine($"Barcode processing error: {ex.Message}");
            return;
        }
        catch (Exception ex)
        {
            // Handle any other unexpected errors.
            Console.WriteLine($"Unexpected error: {ex.Message}");
            return;
        }

        try
        {
            // Write all decoded texts to the output file, one per line.
            File.WriteAllLines(outputPath, decodedTexts);
            Console.WriteLine($"Decoded texts saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report failures when writing the output file.
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}