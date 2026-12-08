// Title: Generate QR Code and return PNG image as Base64 (simulated REST)
// Description: Demonstrates how to create a QR Code barcode using Aspose.BarCode, convert it to a PNG byte array, and output the image as a Base64 string, which mimics a REST API response.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on QR Code creation. It showcases the BarcodeGenerator class with EncodeTypes.QR, configuration of X‑Dimension and error correction level, and saving the barcode to a PNG stream. Developers building web services or APIs often need to generate barcode images on‑the‑fly and return them as binary or Base64 data in HTTP responses.
// Prompt: Generate QR Code barcode and provide a REST endpoint that returns barcode as PNG stream.
// Tags: qr code, barcode generation, png, rest api, aspose.barcode, barcodegenerator, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides a console demonstration of generating a QR Code barcode and returning it as a PNG byte array.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates QR code from command‑line argument or default text, obtains PNG bytes, and writes a Base64 representation to the console (simulating a REST response).
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is used as the QR code text.</param>
    static void Main(string[] args)
    {
        // Determine QR code content: use first argument if supplied, otherwise fallback to a default string.
        string codeText = args.Length > 0 ? args[0] : "Hello Aspose";

        // Generate the QR code PNG data.
        byte[] pngData = GenerateQrCode(codeText);

        // Simulate a REST API response by printing the PNG data as a Base64 string.
        Console.WriteLine("QR Code PNG Base64:");
        Console.WriteLine(Convert.ToBase64String(pngData));

        // In a real REST service the byte array would be written directly to the HTTP response
        // with the content type set to "image/png".
    }

    /// <summary>
    /// Creates a QR Code barcode for the specified text and returns the image as a PNG byte array.
    /// </summary>
    /// <param name="codeText">The text to encode in the QR Code.</param>
    /// <returns>PNG image data representing the generated QR Code.</returns>
    static byte[] GenerateQrCode(string codeText)
    {
        // Initialize the barcode generator with QR encoding and the provided text.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Optional: adjust module size (XDimension) and set error correction level.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

            // Save the generated barcode to a memory stream in PNG format.
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                // Return the stream contents as a byte array.
                return ms.ToArray();
            }
        }
    }
}