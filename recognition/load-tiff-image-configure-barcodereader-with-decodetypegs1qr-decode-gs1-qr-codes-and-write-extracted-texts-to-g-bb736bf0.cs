// Title: Decode GS1 QR codes from a multi-page TIFF image
// Description: Demonstrates loading a TIFF file, configuring BarCodeReader for GS1 QR decoding, and writing the extracted barcode texts to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader with specific DecodeType (GS1QR) to process image files. Typical use cases include batch processing of scanned documents or multi-page TIFFs to extract GS1 QR data for inventory or logistics systems. Developers often need to configure the reader, iterate over results, and persist the decoded values.
// Prompt: Load a TIFF image, configure BarCodeReader with DecodeType.GS1QR, decode GS1 QR codes, and write extracted texts to gs1qr_output.txt.
// Tags: gs1qr, barcode, decoding, tiff, aspose.barcode, file-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates decoding GS1 QR barcodes from a TIFF image and saving results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads the input TIFF, decodes GS1 QR codes, and writes each decoded text to an output file.
    /// </summary>
    static void Main()
    {
        // Define input TIFF file and output text file paths
        string imagePath = "input.tif";
        string outputPath = "gs1qr_output.txt";

        // Verify that the input image exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Ensure a clean output file by deleting any existing file with the same name
        if (File.Exists(outputPath))
        {
            File.Delete(outputPath);
        }

        // Set the decode type to GS1 QR for the reader
        BaseDecodeType decodeType = DecodeType.GS1QR;

        // Initialize the BarCodeReader with the image path and specified decode type
        using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
        {
            // Iterate through all detected barcodes in the image
            foreach (var result in reader.ReadBarCodes())
            {
                // Extract the decoded text from the current barcode
                string text = result.CodeText;

                // Append the decoded text to the output file, each on a new line
                File.AppendAllText(outputPath, text + Environment.NewLine);

                // Optionally, write the decoded text to the console for immediate feedback
                Console.WriteLine($"Decoded: {text}");
            }
        }

        // Inform the user that processing is complete and indicate the output location
        Console.WriteLine($"Decoding completed. Results saved to {outputPath}");
    }
}