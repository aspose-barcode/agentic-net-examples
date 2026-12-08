// Title: Generate QR Code barcode and output as Base64 data URL for ASP.NET Core
// Description: This example creates a QR Code using Aspose.BarCode, saves it as a PNG image in memory, and encodes the image to a Base64 data URL that can be sent in an HTTP response.
// Category-Description: Demonstrates Aspose.BarCode barcode generation in ASP.NET Core applications. It uses the BarcodeGenerator class with EncodeTypes.QR, configures QR error correction, and saves the result with BarCodeImageFormat. Typical scenarios include dynamically creating QR codes for URLs, authentication tokens, or product information and returning them directly to the client via HttpResponse. Developers often need to stream the image bytes without writing to disk.
// Prompt: Generate QR Code barcode and write image directly to HTTP response stream in ASP.NET Core.
// Tags: qr code, barcode generation, aspnet core, png, base64, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR Code barcode and preparing it for HTTP response output.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the QR Code, converts it to PNG, and writes a Base64 data URL to the console.
    /// </summary>
    static void Main()
    {
        // Define the content to encode in the QR code.
        string codeText = "https://example.com";

        // Initialize the barcode generator for QR code symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Optional: set the QR error correction level to improve readability.
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

            // Save the generated barcode image to a memory stream in PNG format.
            using (MemoryStream ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                byte[] imageBytes = ms.ToArray();

                // Convert the image bytes to a Base64 string for embedding in a data URL.
                string base64 = Convert.ToBase64String(imageBytes);
                Console.WriteLine("data:image/png;base64," + base64);
            }
        }

        // In a real ASP.NET Core controller you would set:
        //   HttpResponse.ContentType = "image/png";
        // and write the imageBytes directly to HttpResponse.Body.
    }
}