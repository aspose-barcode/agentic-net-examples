// Title: Decode QR barcode from Base64‑encoded image string
// Description: Generates a QR code, converts it to a Base64 string, then decodes the string back to an image and reads the embedded barcode data.
// Category-Description: This example demonstrates Aspose.BarCode generation and recognition APIs. It shows how to create a barcode image with BarcodeGenerator, serialize it to Base64, and later reconstruct the image for decoding using BarCodeReader. Developers working with QR codes, data exchange via text payloads, or image‑based storage will find these patterns useful for embedding and extracting information without persisting files.
// Prompt: Read barcode data from a base64‑encoded image string and decode the embedded information.
// Tags: qr, barcode, base64, decode, generation, recognition, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates how to generate a QR barcode, encode it as a Base64 string,
/// decode the string back to an image, and read the barcode data using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the generation, Base64 conversion,
    /// and barcode decoding steps.
    /// </summary>
    static void Main(string[] args)
    {
        // ------------------------------------------------------------
        // 1. Generate a QR barcode and obtain its Base64 representation
        // ------------------------------------------------------------
        string originalText = "HelloWorld";
        string base64Image;

        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, originalText))
        {
            // Set the module size (pixel dimension) for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            using (MemoryStream ms = new MemoryStream())
            {
                // Save the generated barcode image to a memory stream in PNG format
                generator.Save(ms, BarCodeImageFormat.Png);

                // Convert the image bytes to a Base64 string for transport or storage
                base64Image = Convert.ToBase64String(ms.ToArray());
            }
        }

        // Output the Base64 string (optional, for verification)
        Console.WriteLine("Base64 Image:");
        Console.WriteLine(base64Image);
        Console.WriteLine();

        // ------------------------------------------------------------
        // 2. Decode the Base64 string back to an image and read the barcode
        // ------------------------------------------------------------
        // Convert the Base64 string back to a byte array representing the PNG image
        byte[] imageBytes = Convert.FromBase64String(base64Image);

        using (MemoryStream imageStream = new MemoryStream(imageBytes))
        {
            // Initialize the barcode reader to detect all supported barcode types
            using (BarCodeReader reader = new BarCodeReader(imageStream, DecodeType.AllSupportedTypes))
            {
                // Read all barcodes found in the image
                BarCodeResult[] results = reader.ReadBarCodes();

                if (results.Length == 0)
                {
                    Console.WriteLine("No barcode detected.");
                }
                else
                {
                    // Iterate through each detected barcode and display its details
                    foreach (BarCodeResult result in results)
                    {
                        Console.WriteLine($"CodeText: {result.CodeText}");
                        Console.WriteLine($"CodeTypeName: {result.CodeTypeName}");

                        if (result.CodeBytes != null)
                        {
                            Console.WriteLine($"CodeBytes length: {result.CodeBytes.Length}");
                        }

                        Console.WriteLine();
                    }
                }
            }
        }
    }
}