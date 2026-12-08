// Title: Decode 1D barcodes from a PNG image and save results to a text file
// Description: Demonstrates loading a PNG image, scanning it for all 1D barcode symbologies using Aspose.BarCode, and writing each decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader with DecodeType.Types1D to detect multiple 1D symbologies in an image. Typical use cases include batch processing of product images, inventory scanning, and automated data extraction where developers need to read various linear barcodes and store the results for further processing.
// Prompt: Load a PNG image, use DecodeType.Types1D to scan all 1D barcodes, and write each result's CodeText to oneD_codes.txt.
// Tags: barcode, 1d, decode, png, aspose.barcode, barcodereader, outputfile, txt

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program that reads all 1D barcodes from a PNG image and writes the decoded texts to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the image, decodes 1D barcodes, and saves the results.
    /// </summary>
    static void Main()
    {
        // Define input image and output text file paths
        string imagePath = "input.png";
        string outputPath = "oneD_codes.txt";

        // Verify that the input image exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Collection to hold decoded barcode texts
        List<string> codeTexts = new List<string>();

        // Initialize the barcode reader for all 1D symbologies
        using (var reader = new BarCodeReader(imagePath, DecodeType.Types1D))
        {
            // Read all barcodes found in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // Extract the CodeText from each result and store it
            foreach (BarCodeResult result in results)
            {
                codeTexts.Add(result.CodeText);
            }
        }

        // Attempt to write the decoded texts to the output file
        try
        {
            File.WriteAllLines(outputPath, codeTexts);
            Console.WriteLine($"Decoded {codeTexts.Count} barcode(s). Results written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}