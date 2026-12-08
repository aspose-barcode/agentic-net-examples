// Title: Generate QR Code with Binary Encoding from Byte Array
// Description: Demonstrates how to create a QR Code barcode using binary encoding mode from a byte array and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on QR Code creation with specific encoding modes. It showcases the use of BarcodeGenerator, EncodeTypes, QREncodeMode, and BarCodeImageFormat classes to produce barcodes for binary data scenarios, a common requirement for embedding raw files or custom data streams in QR codes. Developers often need to generate such barcodes for data exchange, authentication, or compact storage purposes.
// Prompt: Generate a QR Code barcode using binary encoding mode from a byte array and save as PNG.
// Tags: qr code, binary encoding, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR Code barcode from a byte array using binary encoding mode
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the binary data to encode in the QR Code.
        byte[] data = { 0xFF, 0xFE, 0xFD, 0xFC, 0xFB, 0xFA, 0xF9 };

        // Build the full output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "QrBinary.png");

        // Create a BarcodeGenerator for QR Code symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR))
        {
            // Set the binary data as the code text.
            generator.SetCodeText(data);

            // Configure the QR Code to use binary encoding mode.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Binary;

            // Save the generated QR Code as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR Code image has been saved.
        Console.WriteLine($"QR Code saved to: {outputPath}");
    }
}