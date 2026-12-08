// Title: Read QR Code from PNG, extract raw bytes and save as Base64 strings
// Description: The example reads barcodes from a PNG image, extracts the raw CodeBytes for each detected barcode, encodes them to Base64, and writes the results to a text file.
// Category-Description: This sample belongs to the Aspose.BarCode barcode recognition category, demonstrating how to use BarCodeReader to detect any supported symbology, retrieve raw byte data via the CodeBytes property, and process it for custom output. Developers often need to decode barcode payloads for storage, transmission, or further analysis, and this example shows the typical workflow using Aspose.BarCode Generation for creating test images and Recognition for extracting data.
// Prompt: Read barcodes from a PNG, extract CodeBytes and encode each as base64, then save the base64 strings to a text file.
// Tags: barcode,qr,recognition,base64,output,textfile,aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading barcodes from an image, extracting raw byte data,
/// converting it to Base64 strings, and saving the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a sample PNG if missing,
    /// reads all barcodes, converts their CodeBytes to Base64, and writes them out.
    /// </summary>
    static void Main()
    {
        // Paths for input image and output text file
        string imagePath = "sample.png";
        string outputPath = "base64.txt";

        // If the sample image does not exist, create a QR code image for demonstration
        if (!File.Exists(imagePath))
        {
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "SampleData"))
            {
                // Set QR code module size (pixel dimension)
                generator.Parameters.Barcode.XDimension.Pixels = 4f;
                // Save the generated barcode as a PNG file
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // Collect Base64 strings for each detected barcode
        List<string> base64Lines = new List<string>();

        // Initialize the barcode reader for all supported symbologies
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Iterate through all detected barcode results
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Ensure the barcode provides raw byte data
                if (result.CodeBytes != null && result.CodeBytes.Length > 0)
                {
                    // Convert raw bytes to a Base64 string
                    string base64 = Convert.ToBase64String(result.CodeBytes);
                    // Store the Base64 string for later output
                    base64Lines.Add(base64);
                }
            }
        }

        // Write all Base64 strings to the output text file (one per line)
        File.WriteAllLines(outputPath, base64Lines);

        // Inform the user about the processing result
        Console.WriteLine($"Processed {base64Lines.Count} barcode(s). Base64 strings saved to '{outputPath}'.");
    }
}