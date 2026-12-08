// Title: Read barcode data from PNG and export to text file
// Description: Demonstrates how to load a PNG image, decode all supported barcode types, and write each barcode's text and raw byte values to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader, DecodeType, and BarCodeResult classes. Typical scenarios include batch processing of scanned images, extracting encoded information for inventory or document management, and logging raw byte data for further analysis. Developers often need to read multiple barcodes from a single image and persist the results in a readable format.
// Prompt: Read barcodes from a PNG, retrieve CodeText and CodeBytes, and write each pair on separate lines in a text file.
// Tags: barcode, read, png, codetext, codebytes, text file, aspose.barcode, barcodereader, decodetype, barcoderesult

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads all supported barcodes from a PNG image
/// and writes each barcode's text and raw byte representation to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input PNG file and output text file paths.
        string inputPath = "barcode.png";
        string outputPath = "barcode_output.txt";

        // Verify that the input file exists before attempting to read.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize the barcode reader to decode all supported barcode types.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
        {
            // Read all barcodes found in the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Open a StreamWriter to create/overwrite the output text file.
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                // Iterate through each detected barcode result.
                foreach (BarCodeResult result in results)
                {
                    // Write the decoded text value.
                    writer.WriteLine($"CodeText:{result.CodeText}");

                    // Convert raw byte data to a hyphen-separated hex string, if available.
                    string bytesHex = result.CodeBytes != null ? BitConverter.ToString(result.CodeBytes) : string.Empty;
                    writer.WriteLine($"CodeBytes:{bytesHex}");
                }
            }
        }

        // Inform the user that processing is complete.
        Console.WriteLine($"Results written to {outputPath}");
    }
}