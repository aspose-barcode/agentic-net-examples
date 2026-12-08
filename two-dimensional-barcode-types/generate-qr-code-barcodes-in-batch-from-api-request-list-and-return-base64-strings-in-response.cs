// Title: Batch QR Code Generation and Base64 Output
// Description: Demonstrates generating multiple QR Code barcodes from a list of strings and returning each as a Base64‑encoded PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator with QR symbology. It covers setting QR parameters (X‑dimension, ECI encoding, error correction) and converting the generated images to Base64 strings for API responses. Developers creating bulk barcode services or embedding barcodes in JSON payloads will find this pattern useful.
// Prompt: Generate QR Code barcodes in batch from API request list and return base64 strings in response.
// Tags: qr code, batch generation, base64, png, aspose.barcode, barcodegenerator, encode types, api response

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates QR Code barcodes in bulk and outputs each image as a Base64 string.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates QR codes for a predefined list of texts, encodes each PNG image to Base64,
    /// and writes the results to the console.
    /// </summary>
    static void Main()
    {
        // Define a batch of sample texts to be encoded as QR codes.
        List<string> requestTexts = new List<string>
        {
            "Hello World",
            "https://example.com",
            "Aspose.BarCode QR 1",
            "1234567890",
            "😀 Unicode Test"
        };

        // Collection that will hold the Base64 representations of the generated barcodes.
        List<string> base64Results = new List<string>();

        // Iterate over each text, generate a QR code, and store its Base64 string.
        for (int i = 0; i < requestTexts.Count; i++)
        {
            string text = requestTexts[i];

            // Initialize the barcode generator with QR symbology and the current text.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, text))
            {
                // Configure QR-specific parameters.
                generator.Parameters.Barcode.XDimension.Pixels = 8;                     // Size of a single module.
                generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;        // Enable ECI for Unicode support.
                generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;      // Use UTF‑8 encoding.
                generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;    // Medium error correction.

                // Save the generated barcode to a memory stream in PNG format.
                using (MemoryStream ms = new MemoryStream())
                {
                    generator.Save(ms, BarCodeImageFormat.Png);

                    // Convert the PNG byte array to a Base64 string and add it to the results list.
                    string base64 = Convert.ToBase64String(ms.ToArray());
                    base64Results.Add(base64);
                }
            }
        }

        // Output each Base64 string to the console for verification or downstream processing.
        for (int i = 0; i < base64Results.Count; i++)
        {
            Console.WriteLine($"Barcode {i + 1} Base64:");
            Console.WriteLine(base64Results[i]);
            Console.WriteLine();
        }
    }
}