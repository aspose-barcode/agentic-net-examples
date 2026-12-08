// Title: Read barcodes from PNG and save texts to a file
// Description: Demonstrates how to load a PNG image with Aspose.BarCode's BarCodeReader, extract the CodeText of each detected barcode, and write the results line‑by‑line to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with DecodeType.AllSupportedTypes to detect multiple symbologies in an image. Typical scenarios include batch processing of scanned documents, inventory images, or any workflow where barcode data must be extracted automatically. Developers often need to read images, iterate over BarCodeResult objects, and persist the extracted CodeText values for downstream processing.
// Prompt: Read a PNG image with BarCodeReader, extract each CodeText, and save them line‑by‑line to a text file.
// Tags: barcode, png, read, extraction, codetext, textfile, aspose.barcode, barcodereader, decode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a PNG image, extracts all barcode texts, and writes them to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional command‑line arguments for input and output paths,
    /// reads barcodes using <see cref="BarCodeReader"/>, and saves each CodeText on a separate line.
    /// </summary>
    /// <param name="args">
    /// args[0] – path to the input PNG image (default: "barcode.png").
    /// args[1] – path to the output text file (default: "barcodes.txt").
    /// </param>
    static void Main(string[] args)
    {
        // Determine input and output file paths, using defaults when arguments are missing.
        string inputPath = args.Length > 0 ? args[0] : "barcode.png";
        string outputPath = args.Length > 1 ? args[1] : "barcodes.txt";

        // Verify that the input image exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Collection to hold the extracted barcode texts.
        List<string> codeTexts = new List<string>();

        try
        {
            // Initialize the reader to decode all supported barcode types from the image.
            using (var reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
            {
                // Iterate through each detected barcode result.
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Add non‑empty CodeText values to the list.
                    if (!string.IsNullOrEmpty(result.CodeText))
                    {
                        codeTexts.Add(result.CodeText);
                    }
                }
            }
        }
        catch (ArgumentException ex)
        {
            // Handle errors such as unsupported image format or corrupted file.
            Console.WriteLine($"Error loading image: {ex.Message}");
            return;
        }

        try
        {
            // Write all extracted texts to the output file, one per line.
            File.WriteAllLines(outputPath, codeTexts);
            Console.WriteLine($"Extracted {codeTexts.Count} barcode(s) to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            // Report any I/O errors that occur while writing the file.
            Console.WriteLine($"Error writing output file: {ex.Message}");
        }
    }
}