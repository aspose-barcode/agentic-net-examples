// Title: Decode barcodes from an image with tolerance for errors
// Description: Demonstrates loading a barcode image, enabling AllowIncorrectBarcodes to tolerate imperfect scans, decoding all supported symbologies, and writing the results to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the BarCodeReader class with QualitySettings. It illustrates typical use cases such as batch processing of scanned images, handling damaged or low‑quality barcodes, and exporting decoded data for downstream processing. Developers often need to configure tolerance settings, iterate over multiple results, and persist output in a simple format.
// Prompt: Load a barcode image, enable AllowIncorrectBarcodes, decode, and save results to a text file.
// Tags: barcode, decoding, allowincorrectbarcodes, text output, aspose.barcode, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates decoding barcodes from an image file while allowing incorrect barcodes,
/// and writing the decoded information to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional command‑line arguments for input image path and output text file path.
    /// </summary>
    /// <param name="args">
    /// [0] – path to the barcode image (default: "barcode.png");
    /// [1] – path to the result file (default: "result.txt").
    /// </param>
    static void Main(string[] args)
    {
        // Determine input and output paths, using defaults if arguments are missing.
        string imagePath = args.Length > 0 ? args[0] : "barcode.png";
        string outputPath = args.Length > 1 ? args[1] : "result.txt";

        // Verify that the specified image file exists before attempting to read.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Create a BarCodeReader that attempts to decode all supported barcode types.
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Enable tolerance for imperfect or partially damaged barcodes.
            reader.QualitySettings.AllowIncorrectBarcodes = true;

            // Perform the decoding operation and retrieve all results.
            var results = reader.ReadBarCodes();

            // Write the decoding summary and each barcode's details to the output text file.
            using (var writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine($"Barcodes read: {results.Length}");
                foreach (var result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }
        }

        // Inform the user that processing has completed successfully.
        Console.WriteLine($"Decoding completed. Results saved to {outputPath}");
    }
}