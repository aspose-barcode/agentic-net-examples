// Title: Decode QR barcodes from PNG using UTF7 encoding and save to text file
// Description: Demonstrates reading a PNG image, extracting QR code payloads with UTF7 encoding, and writing the decoded strings to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the BarCodeReader class for QR code decoding. It illustrates typical use cases such as batch processing of images to extract embedded data, handling multiple barcodes per image, and persisting results. Developers working with barcode scanning, data extraction, or automated document workflows can reference this pattern for quick integration.
// Prompt: Read a PNG image, decode payloads using GetCodeText(Encoding.UTF7), and save the strings to a text file.
// Tags: qr, barcode, decoding, utf7, text file, aspose.barcode, barcodereader

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a PNG image, decodes QR barcodes using UTF7 encoding,
/// and writes the extracted text strings to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input image path and output text file path.
        string inputImagePath = "barcode.png";
        string outputTextPath = "decoded.txt";

        // Verify that the input file exists before attempting to read it.
        if (!File.Exists(inputImagePath))
        {
            Console.WriteLine($"Input file not found: {inputImagePath}");
            return;
        }

        // Collection to hold decoded barcode texts.
        List<string> decodedTexts = new List<string>();

        // Initialize BarCodeReader for QR code decoding.
        using (BarCodeReader reader = new BarCodeReader(inputImagePath, DecodeType.QR))
        {
            // Iterate through all detected barcodes in the image.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Decode the barcode payload using UTF7 encoding.
                string text = result.GetCodeText(Encoding.UTF7);
                decodedTexts.Add(text);
            }
        }

        // Attempt to write all decoded strings to the output file.
        try
        {
            File.WriteAllLines(outputTextPath, decodedTexts);
            Console.WriteLine($"Decoded {decodedTexts.Count} barcode(s). Results saved to: {outputTextPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}