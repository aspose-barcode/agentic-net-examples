// Title: Read Code39 and PDF417 barcodes from a GIF and export to CSV
// Description: Demonstrates loading a GIF image, configuring a custom scan set for Code39 and PDF417 symbologies, reading the barcodes, and writing the results to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showing how to use BarCodeReader with DecodeType.ScanSets to limit scanning to specific symbologies such as Code39 and PDF417. Typical use cases include processing images that contain only certain barcode types to improve performance and accuracy. Developers often need to load images, set read types, iterate results, and export data, which this sample illustrates.
// Prompt: Load a GIF picture, create custom scan set with DecodeType.Code39 and DecodeType.Pdf417 via DecodeType.ScanSets, read barcodes, and save to custom_scan.csv.
// Tags: code39, pdf417, barcode recognition, csv export, aspose.barcode, barcodereader

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads Code39 and PDF417 barcodes from a GIF image
/// and saves the results to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the image, configures a custom scan set,
    /// reads barcodes, and writes the output to "custom_scan.csv".
    /// </summary>
    /// <param name="args">Optional command‑line argument specifying the image path.</param>
    static void Main(string[] args)
    {
        // Determine the image path: use first argument or default to "sample.gif"
        string imagePath = args.Length > 0 ? args[0] : "sample.gif";

        // Verify that the image file exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Prepare CSV lines with header
        List<string> csvLines = new List<string>();
        csvLines.Add("CodeType,CodeText");

        // Initialize the barcode reader
        using (var reader = new BarCodeReader())
        {
            // Load the image into the reader
            reader.SetBarCodeImage(imagePath);

            // Configure a custom scan set to read only Code39 and PDF417 barcodes
            reader.SetBarCodeReadType(DecodeType.Code39, DecodeType.Pdf417);

            // Perform the recognition
            BarCodeResult[] results = reader.ReadBarCodes();

            // Append each recognized barcode to the CSV collection
            foreach (BarCodeResult result in results)
            {
                csvLines.Add($"{result.CodeTypeName},{result.CodeText}");
            }
        }

        // Write all collected CSV lines to the output file
        string csvPath = "custom_scan.csv";
        File.WriteAllLines(csvPath, csvLines);

        // Inform the user where the results were saved
        Console.WriteLine($"Results saved to {csvPath}");
    }
}