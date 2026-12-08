// Title: Read PNG barcode with disabled inverse image and complex background, save decoded text
// Description: Demonstrates how to read a PNG image containing barcodes while disabling inverse image and complex background detection, then write the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode image‑recognition category, illustrating how to configure quality settings for barcode scanning. It uses BarCodeReader, QualitySettings, and DecodeType to handle common scenarios such as low‑contrast or noisy images where inverse image and complex background detection must be turned off. Developers often need this pattern when extracting data from scanned documents, product images, or receipts.
// Prompt: Read a supplied PNG with InverseImageMode.Disabled and ComplexBackgroundMode.Disabled, and save decoded text to a local file.
// Tags: barcode, reading, png, inverseimagemode, complexbackgroundmode, file-output, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads barcodes from a PNG image with specific quality settings
/// and writes the decoded text to an output file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional input and output file paths, reads barcodes,
    /// and saves the decoded text.
    /// </summary>
    /// <param name="args">
    /// args[0] – path to the input PNG image (optional, defaults to "sample.png").
    /// args[1] – path to the output text file (optional, defaults to input file name with .txt extension).
    /// </param>
    static void Main(string[] args)
    {
        // Determine input image path (use argument if provided, otherwise default)
        string inputPath;
        if (args.Length >= 1 && !string.IsNullOrWhiteSpace(args[0]))
        {
            inputPath = args[0];
        }
        else
        {
            // Default sample path (adjust as needed)
            inputPath = "sample.png";
        }

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Determine output text file path (use argument if provided, otherwise change extension to .txt)
        string outputPath;
        if (args.Length >= 2 && !string.IsNullOrWhiteSpace(args[1]))
        {
            outputPath = args[1];
        }
        else
        {
            outputPath = Path.ChangeExtension(inputPath, ".txt");
        }

        // List to collect decoded texts from all detected barcodes
        var decodedTexts = new System.Collections.Generic.List<string>();

        // Initialize BarCodeReader with all supported barcode types
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
        {
            // Disable inverse image detection and complex background handling
            reader.QualitySettings.InverseImage = InverseImageMode.Disabled;
            reader.QualitySettings.ComplexBackground = ComplexBackgroundMode.Disabled;

            // Read all barcodes from the image
            BarCodeResult[] results = reader.ReadBarCodes();
            foreach (BarCodeResult result in results)
            {
                // Add non‑empty decoded text to the collection
                if (!string.IsNullOrEmpty(result.CodeText))
                {
                    decodedTexts.Add(result.CodeText);
                }
            }
        }

        // Write the collected decoded texts to the output file
        try
        {
            string content = string.Join(Environment.NewLine, decodedTexts);
            File.WriteAllText(outputPath, content);
            Console.WriteLine($"Decoded text saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}