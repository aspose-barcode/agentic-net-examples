// Title: Read QR barcode from byte array with UTF-16 detection
// Description: Demonstrates generating a QR code with UTF-16 text, saving it to a memory stream, and reading it back using BarCodeReader with DetectEncoding enabled.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader for decoding them, focusing on handling Unicode (UTF-16) content. Developers often need to generate barcodes from multilingual text and ensure correct decoding, making DetectEncoding a key setting in recognition scenarios.
// Prompt: Use BarCodeReader to read a barcode from a byte array and ensure DetectEncoding correctly decodes UTF16 content.
// Tags: qr, utf-16, barcode generation, barcode recognition, detectencoding, aspose.barcode, csharp

using System;
using System.IO;
using System.Text;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a QR code with UTF-16 encoded text,
/// saves it to a memory stream, and reads it back using BarCodeReader
/// with DetectEncoding enabled to correctly decode the content.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, storage,
    /// and recognition while demonstrating UTF-16 handling.
    /// </summary>
    static void Main()
    {
        // Generate a QR barcode with UTF-16 encoded text
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, ""))
        {
            // Set module size (pixel dimension) for the barcode image
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Assign the code text using explicit Unicode (UTF-16) encoding
            generator.SetCodeText("こんにちは", Encoding.Unicode);

            // Save the generated barcode image into a memory stream as PNG
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                byte[] imageBytes = ms.ToArray(); // Convert stream to byte array

                // Create a new stream from the byte array for reading
                using (var imageStream = new MemoryStream(imageBytes))
                {
                    // Initialize the barcode reader for QR codes
                    using (var reader = new BarCodeReader(imageStream, DecodeType.QR))
                    {
                        // Enable automatic detection of the text encoding
                        reader.BarcodeSettings.DetectEncoding = true;

                        // Iterate through all detected barcodes (should be one)
                        foreach (var result in reader.ReadBarCodes())
                        {
                            Console.WriteLine($"CodeType: {result.CodeTypeName}");
                            Console.WriteLine($"CodeText: {result.CodeText}");
                        }
                    }
                }
            }
        }
    }
}