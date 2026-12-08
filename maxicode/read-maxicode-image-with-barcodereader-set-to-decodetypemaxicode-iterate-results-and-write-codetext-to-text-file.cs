// Title: Read MaxiCode barcode from image and write results to a text file
// Description: Demonstrates how to decode a MaxiCode image using Aspose.BarCode's BarCodeReader and save the extracted CodeText values to a text file.
// Category-Description: This example belongs to the barcode decoding category of Aspose.BarCode, showcasing the use of BarCodeReader with DecodeType.MaxiCode. It illustrates typical scenarios such as extracting data from shipping labels or inventory tags where MaxiCode is used. Developers often need to read barcodes from images and process the text output for downstream systems.
// Prompt: Read a MaxiCode image with BarCodeReader set to DecodeType.MaxiCode, iterate results, and write CodeText to a text file.
// Tags: maxicode, barcode, decoding, text file, aspose.barcode, barcodereader, decode type

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program to read MaxiCode barcodes from an image and write the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Decodes MaxiCode barcodes in the specified image and writes each CodeText to a text file.
    /// </summary>
    static void Main()
    {
        // Path to the source image containing MaxiCode barcodes.
        string imagePath = "maxicode.png";

        // Path to the output text file where decoded values will be stored.
        string outputPath = "maxicode_results.txt";

        // Verify that the image file exists before attempting to read.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        try
        {
            // Initialize BarCodeReader for MaxiCode decoding.
            using (var reader = new BarCodeReader(imagePath, DecodeType.MaxiCode))
            {
                // Read all barcodes from the image.
                BarCodeResult[] results = reader.ReadBarCodes();

                // Write each decoded CodeText to the output file.
                using (var writer = new StreamWriter(outputPath, false))
                {
                    foreach (var result in results)
                    {
                        writer.WriteLine(result.CodeText);
                    }
                }

                // Inform the user about the operation outcome.
                Console.WriteLine($"Decoded {results.Length} barcode(s). Results written to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}