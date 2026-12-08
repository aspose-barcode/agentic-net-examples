// Title: Generate QR Code and Export to MemoryStream
// Description: Demonstrates creating a QR Code barcode with Aspose.BarCode, applying high error correction, and saving the image to a MemoryStream in PNG format for API consumption.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce QR Code images. Typical scenarios include generating barcodes on-the-fly for web services, embedding them in documents, or transmitting them via APIs. Developers often need to create barcodes in memory without writing to disk, and this pattern provides a concise solution.
// Prompt: Generate QR Code barcode and export image to memory stream for API consumption.
// Tags: qr code, barcode generation, memory stream, png, aspose.barcode, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a QR Code barcode and writes it to a memory stream.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR Code, sets a high error correction level,
    /// and saves the resulting PNG image into a <see cref="MemoryStream"/>.
    /// </summary>
    static void Main()
    {
        // Define the text to encode in the QR code.
        string codeText = "https://example.com";

        // Initialize the QR code generator with the desired symbology and data.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Configure the QR code to use the highest error correction level (Level H).
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;

            // Create a memory stream to hold the generated PNG image.
            using (var memoryStream = new MemoryStream())
            {
                // Save the barcode image directly into the memory stream in PNG format.
                generator.Save(memoryStream, BarCodeImageFormat.Png);

                // For demonstration purposes, output the size of the generated image.
                Console.WriteLine($"QR code image generated. Stream length: {memoryStream.Length} bytes");
            }
        }
    }
}