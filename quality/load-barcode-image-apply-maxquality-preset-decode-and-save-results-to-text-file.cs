// Title: Decode Barcode Image with MaxQuality and Save Results to Text File
// Description: Demonstrates loading a barcode image, applying the MaxQuality preset for high‑accuracy recognition, decoding all supported symbologies, and writing the decoded information to a text file.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, illustrating how to use BarCodeReader with QualitySettings to achieve optimal decoding results. It covers typical use cases such as batch processing of barcode images, extracting detailed decoding data, and persisting results. Developers working with barcode scanning, inventory systems, or data extraction will find these patterns useful.
// Prompt: Load a barcode image, apply MaxQuality preset, decode, and save results to a text file.
// Tags: barcode, decode, maxquality, textfile, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a barcode image, applies the MaxQuality preset,
/// decodes all supported barcode types, and writes the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define input image path and output text file path.
        string imagePath = "barcode.png";
        string outputPath = "decode_results.txt";

        // Verify that the barcode image file exists before proceeding.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        try
        {
            // Initialize the barcode reader for the image, supporting all barcode types.
            using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
            {
                // Apply the highest quality settings to improve decoding accuracy.
                reader.QualitySettings = QualitySettings.MaxQuality;

                // Perform the decoding operation and retrieve all detected barcodes.
                var results = reader.ReadBarCodes();

                // Write each decoding result to the output text file.
                using (var writer = new StreamWriter(outputPath, false))
                {
                    foreach (var result in results)
                    {
                        writer.WriteLine($"Symbology: {result.CodeTypeName}");
                        writer.WriteLine($"CodeText: {result.CodeText}");
                        writer.WriteLine($"Confidence: {result.Confidence}");
                        writer.WriteLine($"ReadingQuality: {result.ReadingQuality}");
                        writer.WriteLine();
                    }
                }
            }

            // Inform the user that decoding has completed successfully.
            Console.WriteLine($"Decoding completed. Results saved to {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}