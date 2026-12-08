// Title: Read barcodes from PNG, sort by byte size, and export code texts
// Description: Demonstrates how to load a PNG image, detect all supported barcodes, sort them by the length of their raw byte data, and write the decoded text values to a text file.
// Category-Description: This example belongs to the Aspose.BarCode reading and data extraction category. It showcases the BarCodeReader class for detecting multiple barcode types, accessing CodeBytes and CodeText properties, and typical post‑processing such as sorting and exporting results. Developers often need to batch‑process images, organize barcodes by size, and persist decoded information for further analysis.
// Prompt: Read barcodes from a PNG, sort by CodeBytes size ascending, and export the corresponding CodeText list to a file.
// Tags: barcode, read, sort, export, txt, aspose.barcode, code128, png

using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode;

/// <summary>
/// Demonstrates reading barcodes from a PNG image, sorting them by raw byte length,
/// and exporting the decoded text values to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a sample barcode if needed,
    /// reads all barcodes from the image, sorts them, and writes the CodeText values.
    /// </summary>
    static void Main()
    {
        // Prepare the path for the input PNG file in the temporary folder.
        string inputPath = Path.Combine(Path.GetTempPath(), "sample.png");

        // Generate a sample barcode image (Code128) if it does not already exist.
        if (!File.Exists(inputPath))
        {
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "ABC123"))
            {
                generator.Save(inputPath, BarCodeImageFormat.Png);
            }
        }

        // Verify that the input file exists before attempting to read.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Set the decode type to read all supported barcode symbologies.
        BaseDecodeType decodeType = DecodeType.AllSupportedTypes;

        // Open the image with BarCodeReader to detect barcodes.
        using (BarCodeReader reader = new BarCodeReader(inputPath, decodeType))
        {
            BarCodeResult[] results;
            try
            {
                // Attempt to read all barcodes from the image.
                results = reader.ReadBarCodes();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Failed to load image: {ex.Message}");
                return;
            }

            // If no barcodes were found, inform the user and exit.
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcodes detected.");
                return;
            }

            // Sort the detected barcodes by the length of their raw CodeBytes (ascending).
            List<BarCodeResult> sorted = results
                .OrderBy(r => r.CodeBytes != null ? r.CodeBytes.Length : 0)
                .ToList();

            // Define the output path for the text file that will contain the CodeText values.
            string outputPath = Path.Combine(Path.GetTempPath(), "CodeTexts.txt");

            // Write each CodeText to the output file, one per line, preserving the sorted order.
            using (StreamWriter writer = new StreamWriter(outputPath))
            {
                foreach (BarCodeResult result in sorted)
                {
                    writer.WriteLine(result.CodeText);
                }
            }

            Console.WriteLine($"Code texts written to: {outputPath}");
        }
    }
}