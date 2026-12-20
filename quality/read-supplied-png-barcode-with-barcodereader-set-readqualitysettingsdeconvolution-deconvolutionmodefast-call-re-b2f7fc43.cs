// Title: Read PNG barcode with fast deconvolution and save results to a text file
// Description: Demonstrates using Aspose.BarCode.BarCodeReader to decode a PNG barcode image, applying fast deconvolution for improved recognition speed, and writing the decoded results to an output text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading category, showcasing how to configure QualitySettings (e.g., DeconvolutionMode) with the BarCodeReader class. Typical use cases include batch processing of scanned images, optimizing recognition performance, and extracting multiple symbologies from a single image. Developers often need to adjust quality settings, handle various DecodeType values, and export results for downstream processing.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.Deconvolution = DeconvolutionMode.Fast, call ReadBarCodes(), save results to output.txt.
// Tags: barcode reading, png, deconvolution, fast, output text, aspose.barcode, barcodereader

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a barcode from a PNG image using Aspose.BarCode,
/// applies fast deconvolution, and writes the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional image path argument, reads barcodes,
    /// and writes each result as "CodeType:CodeText" lines to output.txt.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the image file path.</param>
    static void Main(string[] args)
    {
        // Determine the input image path (default to "barcode.png" if not provided)
        string imagePath = args.Length > 0 ? args[0] : "barcode.png";
        // Define the output text file path
        string outputPath = "output.txt";

        // Verify that the image file exists before attempting to read
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Collect decoded barcode lines for later writing
        List<string> lines = new List<string>();

        // Initialize BarCodeReader for all supported symbologies
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Set deconvolution mode to Fast to speed up processing
            reader.QualitySettings.Deconvolution = DeconvolutionMode.Fast;

            // Perform the barcode detection
            BarCodeResult[] results = reader.ReadBarCodes();

            // Convert each result to a readable string and store it
            foreach (BarCodeResult result in results)
            {
                lines.Add($"{result.CodeTypeName}:{result.CodeText}");
            }
        }

        // Attempt to write the collected results to the output file
        try
        {
            File.WriteAllLines(outputPath, lines);
            Console.WriteLine($"Results written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}