// Title: Read Australia Post barcode from PNG with NTable decoding and write results to file
// Description: Demonstrates loading a PNG image containing an Australia Post barcode, configuring NTable decoding, and writing the detected CodeTypeName and CodeText to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader with specific DecodeType settings. It shows configuring BarcodeSettings for Australia Post barcodes, handling multiple results, and persisting output. Developers working with barcode scanning, custom customer information interpretation, or file‑based processing will find this pattern useful.
// Prompt: Read a PNG Australia Post barcode, configure NTable decoding, and output both CodeTypeName and CodeText to file.
// Tags: australia post, barcode reading, ntable, png, output file, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads an Australia Post barcode from a PNG file,
/// configures NTable decoding, and writes the barcode type and text to a result file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs the barcode reading and result writing.
    /// </summary>
    static void Main()
    {
        // Build full paths for input image and output text file
        string inputPath = Path.Combine(Environment.CurrentDirectory, "AustraliaPostBarcode.png");
        string outputPath = Path.Combine(Environment.CurrentDirectory, "Result.txt");

        // Verify that the input PNG file exists
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Ensure the output file starts empty
        File.WriteAllText(outputPath, string.Empty);

        // Initialize the barcode reader for Australia Post symbology
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AustraliaPost))
        {
            // Set the customer information interpreting type to NTable
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.NTable;

            // Read all barcodes present in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were detected, write a message to the output file
            if (results.Length == 0)
            {
                File.AppendAllText(outputPath, "No barcode detected.");
            }
            else
            {
                // Write each detected barcode's type and text to the output file
                foreach (BarCodeResult result in results)
                {
                    string line = $"CodeTypeName:{result.CodeTypeName}, CodeText:{result.CodeText}{Environment.NewLine}";
                    File.AppendAllText(outputPath, line);
                }
            }
        }

        // Inform the user that processing is complete
        Console.WriteLine($"Decoding completed. Results written to: {outputPath}");
    }
}