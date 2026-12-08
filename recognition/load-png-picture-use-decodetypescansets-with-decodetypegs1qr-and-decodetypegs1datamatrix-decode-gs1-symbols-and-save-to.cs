// Title: Decode GS1 QR and DataMatrix barcodes from a PNG image
// Description: Demonstrates loading a PNG file, configuring the reader to scan GS1 QR and GS1 DataMatrix symbols, and writing decoded results to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader with DecodeType.ScanSets to target specific GS1 symbologies. Developers commonly need to extract GS1 data from images for inventory, logistics, or retail applications, and this pattern shows setting decode types, reading multiple barcodes, and persisting results.
// Prompt: Load a PNG picture, use DecodeType.ScanSets with DecodeType.GS1QR and DecodeType.GS1DataMatrix, decode GS1 symbols, and save to gs1_combined.txt.
// Tags: gs1, qr, datamatrix, barcode, decoding, aspose.barcode, csharp, file-io

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program demonstrating GS1 QR and DataMatrix barcode decoding using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads an image, decodes GS1 barcodes, and writes results to a text file.
    /// </summary>
    /// <param name="args">Optional command‑line argument specifying the input image path.</param>
    static void Main(string[] args)
    {
        // Determine input image path (use first argument or default to "input.png")
        string imagePath = args.Length > 0 ? args[0] : "input.png";
        // Define output text file path
        string outputPath = "gs1_combined.txt";

        // Verify that the input file exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Configure the reader to scan only GS1 QR and GS1 DataMatrix symbols
        BaseDecodeType decodeTypes = DecodeType.ScanSets(DecodeType.GS1QR, DecodeType.GS1DataMatrix);

        // Initialize the barcode reader with the image and specified decode types
        using (BarCodeReader reader = new BarCodeReader(imagePath, decodeTypes))
        {
            // Read all barcodes that match the configured types
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded result to the output text file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine($"Type: {result.CodeTypeName}");
                    writer.WriteLine($"Text: {result.CodeText}");
                    writer.WriteLine();
                }
            }

            // Inform the user about the number of decoded barcodes and output location
            Console.WriteLine($"Decoded {results.Length} GS1 barcode(s). Output written to {outputPath}");
        }
    }
}