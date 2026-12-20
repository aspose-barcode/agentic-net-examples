// Title: Read PNG barcode with high quality and complex background handling, save results to text
// Description: Demonstrates how to decode a barcode from a PNG image using Aspose.BarCode with high-quality settings and complex background mode enabled, then writes the decoded data to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the use of BarCodeReader, QualitySettings, and ComplexBackgroundMode for robust decoding in challenging image conditions. Developers often need to configure high-quality processing and background handling to reliably extract data from barcodes on noisy or textured surfaces, and then persist the results for further processing.
// Prompt: Read a supplied PNG barcode using QualitySettings.HighQuality followed by ComplexBackgroundMode.Enabled, and save decoded results to a text file.
// Tags: barcode, symbology, read, png, highquality, complexbackground, output, text, aspose.barcode, aspose.barcoderecognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a barcode from a PNG image using high-quality settings,
/// enables complex background handling, and writes the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Accepts optional command‑line arguments for input image path and output text file path.
    /// </summary>
    /// <param name="args">[0] – path to the PNG image (default: "barcode.png"); [1] – path to the output text file (default: "decoded.txt").</param>
    static void Main(string[] args)
    {
        // Determine input image path and output text file path, using defaults if not supplied.
        string imagePath = args.Length > 0 ? args[0] : "barcode.png";
        string outputPath = args.Length > 1 ? args[1] : "decoded.txt";

        // Verify that the specified image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize the barcode reader for all supported barcode types.
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Apply high‑quality processing settings.
            reader.QualitySettings = QualitySettings.HighQuality;
            // Enable handling of complex backgrounds (e.g., textured or noisy images).
            reader.QualitySettings.ComplexBackground = ComplexBackgroundMode.Enabled;

            // Perform the barcode detection and decoding.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded result to the output text file in "Type:Value" format.
            using (var writer = new StreamWriter(outputPath, false))
            {
                foreach (var result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }
        }

        // Inform the user that the operation completed successfully.
        Console.WriteLine($"Decoded results saved to {outputPath}");
    }
}