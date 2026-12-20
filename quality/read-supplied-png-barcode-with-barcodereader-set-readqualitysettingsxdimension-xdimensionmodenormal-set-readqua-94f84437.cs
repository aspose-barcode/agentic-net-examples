// Title: Read PNG barcode and save decoded results to a text file
// Description: Demonstrates using Aspose.BarCode.BarCodeReader to read a PNG barcode image, adjust quality settings, and write decoded values to an output text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading category, showcasing how to configure QualitySettings (XDimension and BarcodeQuality) for optimal performance. It uses BarCodeReader, DecodeType, XDimensionMode, and BarcodeQualityMode to decode any supported symbology from an image file. Developers often need such samples when integrating barcode scanning into batch processing or automated CI pipelines.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.XDimension = XDimensionMode.Normal, set read.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low, call ReadBarCodes(), save results to output.txt.
// Tags: barcode, reading, png, text output, aspose.barcode, barcodereader, qualitysettings

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a barcode from a PNG file, applies specific quality settings,
/// and writes the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Accepts an optional command‑line argument for the input image path.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the input PNG file path.</param>
    static void Main(string[] args)
    {
        // Determine input file path (use argument if provided, otherwise default to "barcode.png")
        string inputPath = args.Length > 0 ? args[0] : "barcode.png";
        // Define output text file path
        string outputPath = "output.txt";

        // Verify that the input file exists before attempting to read
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize BarCodeReader for all supported barcode types
        using (var reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
        {
            // Configure quality settings: normal X‑dimension and low barcode quality for faster processing
            reader.QualitySettings.XDimension = XDimensionMode.Normal;
            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low;

            // Perform the barcode reading operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Collect formatted result strings (e.g., "Code128:123456")
            var lines = new List<string>();
            foreach (var result in results)
            {
                lines.Add($"{result.CodeTypeName}:{result.CodeText}");
            }

            // Write all results to the output text file
            File.WriteAllLines(outputPath, lines);
        }

        // Inform the user that processing is complete
        Console.WriteLine($"Results written to {outputPath}");
    }
}