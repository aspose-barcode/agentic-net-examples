// Title: Decode Code128 barcodes from PNG with minimal X-dimension settings
// Description: Demonstrates reading a PNG image, configuring Aspose.BarCode quality settings to use minimal X-dimension, decoding Code128 barcodes, and saving the extracted text to a file.
// Category-Description: This example belongs to the Aspose.BarCode image decoding category, showcasing how to use BarCodeReader with QualitySettings to fine‑tune barcode detection. It highlights key API classes such as BarCodeReader, QualitySettings, XDimensionMode, and DecodeType, which developers commonly use when processing scanned images, adjusting detection sensitivity, and extracting barcode data for downstream processing.
// Prompt: Read a supplied PNG using QualitySettings.NormalQuality followed by XDimensionMode.UseMinimalXDimension and MinimalXDimension=2, and save decoded text to a local file.
// Tags: barcode, code128, decoding, png, file-io, aspose.barcode, qualitysettings, xdimension

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a PNG image, decodes Code128 barcodes using
/// specific quality settings, and writes the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional input file path, decodes barcodes,
    /// and writes the results to "decoded.txt".
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the input PNG path.</param>
    static void Main(string[] args)
    {
        // Determine the input file path (use first argument or default to "input.png").
        string inputPath = args.Length > 0 ? args[0] : "input.png";
        string outputPath = "decoded.txt";

        // Verify that the input file exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize the barcode reader for Code128 symbology.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.Code128))
        {
            // Configure quality settings: normal quality with minimal X‑dimension mode.
            reader.QualitySettings = QualitySettings.NormalQuality;
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            reader.QualitySettings.MinimalXDimension = 2;

            // Perform barcode detection and retrieve all results.
            BarCodeResult[] results = reader.ReadBarCodes();
            List<string> decodedTexts = new List<string>();

            // Extract the text from each detected barcode.
            foreach (BarCodeResult result in results)
            {
                decodedTexts.Add(result.CodeText);
            }

            // Write all decoded texts to the output file, one per line.
            File.WriteAllLines(outputPath, decodedTexts);
            Console.WriteLine($"Decoded {decodedTexts.Count} barcode(s). Output written to {outputPath}");
        }
    }
}