// Title: Decode all supported barcodes from a PNG image and save to text file
// Description: Demonstrates loading a PNG file, configuring the reader to decode all supported barcode types, extracting every barcode found, and writing the results to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with DecodeType.AllSupportedTypes. It shows typical tasks such as loading an image, reading multiple barcodes without filtering, and persisting results, which developers often need when processing bulk scans or batch image files.
// Prompt: Load a PNG file, set decode set to DecodeType.AllSupportedTypes, read all barcodes without filtering, and save results to all_codes.txt.
// Tags: barcode, decoding, png, allsupportedtypes, output, textfile, aspose.barcode, barcodereader

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading all supported barcode types from a PNG image and writing the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Loads the image, decodes barcodes, and saves results.
    /// </summary>
    static void Main()
    {
        // Define the input image path and the output text file path
        string imagePath = "sample.png";
        string outputPath = "all_codes.txt";

        // Verify that the input image file exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        try
        {
            // Initialize the barcode reader to decode all supported barcode types
            using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
            {
                // Read all barcodes found in the image
                var results = reader.ReadBarCodes();

                // Write each decoded barcode (type and text) to the output file
                using (var writer = new StreamWriter(outputPath, false))
                {
                    foreach (var result in results)
                    {
                        writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                    }
                }

                // Inform the user about the number of decoded barcodes and the output location
                Console.WriteLine($"Decoded {results.Length} barcode(s). Results saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during the barcode reading process
            Console.WriteLine($"Error during barcode reading: {ex.Message}");
        }
    }
}