// Title: Decode Unicode Barcodes from PNG and Save to Text File
// Description: This example reads a PNG image containing barcodes, decodes each barcode's text using UTF‑8 encoding, and writes the resulting Unicode strings to a text file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition with explicit UTF‑8 decoding. It uses BarCodeReader, DecodeType, and BarCodeResult to extract data from images, a common task when processing scanned documents or inventory labels. Developers often need to disable automatic encoding detection and retrieve Unicode payloads for further processing or storage.
// Prompt: Read a PNG image, decode Unicode payloads using GetCodeText(Encoding.UTF8), and save the Unicode strings to a text file.
// Tags: barcode, decoding, unicode, png, text file, aspose.barcode, getcodetext, utf8

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program that reads a PNG image, decodes Unicode barcode payloads, and writes them to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Performs barcode reading, UTF‑8 decoding, and writes results to a file.
    /// </summary>
    static void Main()
    {
        // Paths for input image and output text file
        string inputPath = "input.png";
        string outputPath = "decoded.txt";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Initialize the barcode reader for all supported types
            using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
            {
                // Disable automatic encoding detection to enforce explicit UTF‑8 decoding
                reader.BarcodeSettings.DetectEncoding = false;

                // Read all barcodes from the image
                BarCodeResult[] results = reader.ReadBarCodes();

                // Open a StreamWriter with UTF‑8 encoding to write decoded texts
                using (StreamWriter writer = new StreamWriter(outputPath, false, Encoding.UTF8))
                {
                    // Iterate through each detected barcode result
                    foreach (BarCodeResult result in results)
                    {
                        // Decode the barcode text using UTF‑8
                        string decodedText = result.GetCodeText(Encoding.UTF8);
                        // Write the decoded Unicode string to the output file
                        writer.WriteLine(decodedText);
                    }
                }
            }

            Console.WriteLine($"Decoded text saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing
            Console.WriteLine($"Error processing barcode: {ex.Message}");
        }
    }
}