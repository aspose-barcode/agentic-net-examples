// Title: Generate QR Code with binary UTF-8 payload and save as PNG
// Description: Demonstrates creating a QR code that encodes a binary payload of UTF‑8 bytes and saving it to a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on QR code creation using binary encoding. It showcases the BarcodeGenerator class, QR encode mode configuration, and image export. Developers working with barcode generation often need to embed raw binary data, choose appropriate encoding modes, and output images in common formats such as PNG.
// Prompt: Generate QR Code with binary payload of UTF8 bytes for "BinaryUTF8", save to "qr_binary_utf8.png".
// Tags: qr code, binary payload, utf8, png, aspose.barcode, generation

using System;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a QR code containing a binary UTF‑8 payload
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the QR code and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Output file name for the generated QR code image.
        const string outputFile = "qr_binary_utf8.png";

        // Text that will be converted to UTF‑8 bytes and encoded as binary data.
        const string payload = "BinaryUTF8";

        // Convert the payload string to a UTF‑8 byte array.
        byte[] utf8Bytes = Encoding.UTF8.GetBytes(payload);

        // Initialize the barcode generator for QR code symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR))
        {
            // Set the binary data as the code text.
            generator.SetCodeText(utf8Bytes);

            // Configure the QR code to use binary encoding mode.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Binary;

            // Save the generated QR code as a PNG image.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR code image has been saved.
        Console.WriteLine($"QR code saved to {outputFile}");
    }
}