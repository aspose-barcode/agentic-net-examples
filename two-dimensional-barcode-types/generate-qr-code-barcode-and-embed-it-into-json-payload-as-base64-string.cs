// Title: Generate QR Code barcode and embed as Base64 string in JSON
// Description: This example creates a QR Code using Aspose.BarCode, saves it as a PNG image, converts the image to a Base64 string, and wraps it in a JSON payload.
// Category-Description: Demonstrates barcode generation and image export with Aspose.BarCode, focusing on QR Code creation, image format conversion, and data encoding for API communication. Developers commonly use these APIs to embed barcodes in web services, mobile apps, or documents, requiring conversion to Base64 for JSON or XML transport.
// Prompt: Generate QR Code barcode and embed it into a JSON payload as base64 string.
// Tags: qr code, barcode generation, base64, json, aspose.barcode, png, image export

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR Code, encodes it as Base64, and outputs a JSON payload.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates QR Code, converts to Base64, and prints JSON.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Sample data to encode in QR Code
        string codeText = "Hello, World!";

        // Initialize QR Code generator with the desired text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Optional: configure module size (pixel dimension) and error correction level
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

            // Render the barcode to a memory stream in PNG format
            using (MemoryStream ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);

                // Convert the PNG image bytes to a Base64 string
                string base64Image = Convert.ToBase64String(ms.ToArray());

                // Build a simple JSON payload containing the Base64 barcode
                var payload = new { barcode = base64Image };
                string json = JsonSerializer.Serialize(payload);

                // Output the JSON payload to the console
                Console.WriteLine(json);
            }
        }
    }
}