// Title: Generate QR Code with Binary Payload and Save as PNG
// Description: Demonstrates creating a QR code from a custom byte array and saving it as a PNG image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.QR to encode binary data. Developers often need to embed raw byte sequences (e.g., identifiers, encrypted data) into QR codes for machine-to-machine communication. The code shows setting the QR encode mode to Binary, assigning a byte array as the code text, and exporting the result to a PNG file.
// Prompt: Generate QR Code with binary payload of custom bytes {0x01,0x02,0x03}, save to "qr_custom_bytes.png".
// Tags: qr code, binary payload, png, aspose.barcode, generation, encode types

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a QR code from a binary payload and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the QR code and writes it to disk.
    /// </summary>
    static void Main()
    {
        // Define the binary payload to encode in the QR code.
        byte[] payload = new byte[] { 0x01, 0x02, 0x03 };

        // Initialize the barcode generator for QR code symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR))
        {
            // Assign the binary payload as the code text.
            generator.SetCodeText(payload);

            // Configure the QR code to use binary encoding mode.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Binary;

            // Save the generated QR code as a PNG image file.
            generator.Save("qr_custom_bytes.png", BarCodeImageFormat.Png);
        }
    }
}