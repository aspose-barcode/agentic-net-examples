// Title: Read Aztec barcodes from a JPEG image and save decoded text to a file
// Description: Demonstrates loading a JPEG image, using Aspose.BarCode's BarCodeReader with DecodeType.Aztec to decode Aztec symbols, and writing the extracted text to a plain‑text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to work with the BarCodeReader class for Aztec symbology. Typical use cases include scanning product packaging, tickets, or documents that embed Aztec codes and extracting their data for further processing. Developers often need to load image files, specify the desired DecodeType, iterate over detection results, and persist the decoded information.
// Prompt: Load a JPEG image, instantiate BarCodeReader using DecodeType.Aztec, decode Aztec codes, and write text to aztec.txt.
// Tags: aztec, barcode, decoding, jpeg, file-io, aspose.barcode, barcodereader, text-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads Aztec barcodes from a JPEG image and writes the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Loads the image, decodes Aztec symbols, and saves the results to aztec.txt.
    /// </summary>
    static void Main()
    {
        // Paths for input image and output text file
        string imagePath = "input.jpg";
        string outputPath = "aztec.txt";

        // Verify that the input image exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        try
        {
            // Initialize BarCodeReader for Aztec decoding on the specified image
            using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Aztec))
            {
                // Perform the barcode detection
                var results = reader.ReadBarCodes();

                // If no barcodes were found, create an empty output file
                if (results.Length == 0)
                {
                    File.WriteAllText(outputPath, string.Empty);
                }
                else
                {
                    // Write each decoded text line to the output file
                    using (StreamWriter writer = new StreamWriter(outputPath, false))
                    {
                        foreach (BarCodeResult result in results)
                        {
                            writer.WriteLine(result.CodeText);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing
            Console.WriteLine($"Error processing barcode: {ex.Message}");
        }
    }
}