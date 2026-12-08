// Title: Generate QR Code with Automatic Sizing Based on Payload Length
// Description: Demonstrates creating QR Code barcodes where the symbol size automatically adjusts to the length of the input data, and saves them as PNG images.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.QR to produce QR codes. It highlights typical use cases such as dynamic payload handling, automatic version selection, and image export. Developers working with barcode creation often need to generate symbols that adapt to varying data sizes without manually specifying version or size parameters.
// Prompt: Generate QR Code barcode and enable automatic size to adapt to payload length.
// Tags: qr code, automatic sizing, barcode generation, aspose.barcode, png output, encode types, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates QR Code barcodes with automatic sizing based on payload length
/// and saves each barcode as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates an output folder, iterates over a set of payload strings,
    /// generates a QR Code for each payload with auto‑sizing, and writes the resulting images to disk.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define a collection of payload strings with varying lengths
        string[] payloads = new string[]
        {
            "A",
            "Hello World",
            "This is a longer text to test QR code auto sizing.",
            "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua."
        };

        // Iterate through each payload, generate a QR Code, and save it as a PNG file
        for (int i = 0; i < payloads.Length; i++)
        {
            string text = payloads[i];
            string filePath = Path.Combine(outputDir, $"QrAutoSize_{i + 1}.png");

            // Create a BarcodeGenerator for QR encoding with the current payload
            using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.QR, text))
            {
                // Optional: set the module (pixel) size for better visual clarity
                gen.Parameters.Barcode.XDimension.Pixels = 4f;

                // No explicit version or size settings – the generator auto‑sizes the QR Code based on the payload
                gen.Save(filePath, BarCodeImageFormat.Png);
            }

            // Inform the user about the generated file location
            Console.WriteLine($"Generated QR code for payload {i + 1} saved to: {filePath}");
        }
    }
}