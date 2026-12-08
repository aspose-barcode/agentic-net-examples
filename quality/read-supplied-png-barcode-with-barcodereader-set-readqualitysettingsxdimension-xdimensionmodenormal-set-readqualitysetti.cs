// Title: Read PNG barcode and save decoded results to a text file
// Description: Demonstrates using Aspose.BarCode's BarCodeReader to read a PNG barcode, adjust quality settings, and write the decoded values to an output text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to configure QualitySettings (XDimension and BarcodeQuality) for optimal performance. It uses BarCodeReader, DecodeType, XDimensionMode, and BarcodeQualityMode to read any supported symbology from an image file. Developers often need to fine‑tune these settings when processing low‑resolution or noisy barcodes, and then persist the results for further processing.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.XDimension = XDimensionMode.Normal, set read.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low, call ReadBarCodes(), save results to output.txt.
// Tags: barcode reading png output text aspose.barcode qualitysettings xdimensionmode barcodequalitymode

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a barcode from a PNG image, applies specific quality settings,
/// and writes the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths.
        string inputPath = "barcode.png";
        string outputPath = "output.txt";

        // Verify that the input image exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize the BarCodeReader for all supported barcode types.
        using (BarCodeReader read = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
        {
            // Adjust quality settings to improve reading speed for low‑quality images.
            read.QualitySettings.XDimension = XDimensionMode.Normal;
            read.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low;

            // Perform the barcode recognition.
            BarCodeResult[] results = read.ReadBarCodes();

            // Collect formatted result strings.
            var lines = new List<string>();
            foreach (BarCodeResult result in results)
            {
                lines.Add($"{result.CodeTypeName}:{result.CodeText}");
            }

            // Write all results to the output text file.
            File.WriteAllLines(outputPath, lines);
        }

        // Inform the user that processing has completed.
        Console.WriteLine($"Reading completed. Results saved to {outputPath}");
    }
}