// Title: Generate and Decode QR Code from Base64 with Encoding Detection
// Description: Demonstrates creating a QR code, converting it to a Base64 string, then decoding it while automatically detecting Unicode encoding.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for recognizing them, and the DetectEncoding setting for handling Unicode text. Typical scenarios include backend services that receive barcode images as Base64, need to decode them reliably, and return the embedded data.
// Prompt: Develop a backend service that receives base64‑encoded barcode images, decodes them with DetectEncoding enabled, and returns decoded text.
// Tags: qr, barcode, generation, recognition, base64, detectencoding, aspose.barcode

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a QR code, encodes it to Base64, and decodes it with automatic encoding detection.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a QR code, converts it to Base64, and decodes it.
    /// </summary>
    static void Main()
    {
        // Sample text to encode into the QR code
        string originalText = "Hello, Aspose!";

        // Generate a QR code image and obtain its Base64 representation
        string base64Image = GenerateBarcodeBase64(originalText);

        // Decode the Base64 image back to text, with Unicode detection enabled
        DecodeBarcodeBase64(base64Image);
    }

    /// <summary>
    /// Generates a QR code for the specified text and returns the image as a Base64 string.
    /// </summary>
    /// <param name="text">The text to encode into the QR code.</param>
    /// <returns>Base64-encoded PNG image of the generated QR code.</returns>
    static string GenerateBarcodeBase64(string text)
    {
        // Initialize a QR code generator with the provided text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, text))
        {
            // Configure the X-dimension (module size) for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode to a memory stream in PNG format
            using (MemoryStream ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                byte[] imageBytes = ms.ToArray();

                // Convert the image bytes to a Base64 string for transport or storage
                return Convert.ToBase64String(imageBytes);
            }
        }
    }

    /// <summary>
    /// Decodes a Base64-encoded barcode image, enabling automatic Unicode encoding detection.
    /// </summary>
    /// <param name="base64Image">Base64 string representing the barcode image.</param>
    static void DecodeBarcodeBase64(string base64Image)
    {
        // Convert the Base64 string back to raw image bytes
        byte[] imageBytes = Convert.FromBase64String(base64Image);

        // Create a seekable memory stream from the image bytes for the reader
        using (MemoryStream ms = new MemoryStream(imageBytes))
        {
            // Initialize the reader to auto-detect any supported barcode symbology
            using (BarCodeReader reader = new BarCodeReader(ms, DecodeType.AllSupportedTypes))
            {
                // Enable automatic detection of Unicode encoding in the decoded text
                reader.BarcodeSettings.DetectEncoding = true;

                // Iterate through all detected barcodes in the image
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    Console.WriteLine($"Detected Code Type: {result.CodeTypeName}");
                    Console.WriteLine($"Decoded Text: {result.CodeText}");
                }
            }
        }
    }
}