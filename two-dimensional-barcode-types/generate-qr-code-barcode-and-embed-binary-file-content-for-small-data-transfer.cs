// Title: Generate QR Code with Embedded Binary Data
// Description: Demonstrates creating a QR Code barcode that encodes raw binary data and saving it as a PNG image for small data transfer scenarios.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on QR Code creation with binary encoding. It showcases the use of BarcodeGenerator, EncodeTypes.QR, and QR-specific parameters such as EncodeMode and ErrorLevel. Developers commonly use these APIs to embed compact binary payloads (e.g., configuration files or small documents) into QR codes for quick scanning and data exchange.
// Prompt: Generate QR Code barcode and embed binary file content for small data transfer.
// Tags: qr code, binary data, barcode generation, aspose.barcode, png, qrcode, encode mode, error correction

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a QR Code containing binary data and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the QR Code and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Define a small binary payload (e.g., contents of a tiny file) to embed in the QR Code.
        byte[] binaryData = new byte[] { 0xDE, 0xAD, 0xBE, 0xEF, 0x01, 0x02, 0x03, 0x04 };

        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_binary.png");

        // Create a BarcodeGenerator configured for QR Code symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR))
        {
            // Assign the binary payload as the code text; the generator will handle binary encoding.
            generator.SetCodeText(binaryData);

            // Switch the QR encoding mode to Binary to correctly interpret the byte array.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Binary;

            // Optionally set the error correction level (LevelM provides a balance of capacity and resilience).
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

            // Render and save the QR Code image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the generated QR Code image has been saved.
        Console.WriteLine($"QR Code with embedded binary data saved to: {outputPath}");
    }
}