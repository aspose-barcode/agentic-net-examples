// Title: Generate GS1 QR Code from Byte Array and Save as BMP
// Description: Demonstrates creating a GS1 QR Code barcode using a byte array payload, encoding it as Base64, and saving the image as a BMP file.
// Category-Description: Examples of barcode generation with Aspose.BarCode focusing on GS1 symbologies. Shows how to use BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to create and export barcodes. Useful for developers needing to embed custom data in GS1 QR codes for inventory, logistics, or product tracking.
// Prompt: Generate a GS1 QR Code barcode from byte array payload and save as BMP.
// Tags: gs1qr, barcode generation, bmp, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a GS1 QR Code from a byte array and saving it as a BMP image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode and writes the output file.
    /// </summary>
    static void Main()
    {
        // Sample byte array payload to be encoded in the barcode
        byte[] payload = new byte[] { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06 };

        // Convert payload to a Base64 string for embedding in the GS1 QR code
        string base64Data = Convert.ToBase64String(payload);

        // GS1 QR requires Application Identifier (AI) format; AI (90) is used for company internal data
        string gs1CodeText = $"(90){base64Data}";

        // Determine the output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1QR.bmp");

        // Create a barcode generator for GS1 QR with the prepared code text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1QR, gs1CodeText))
        {
            // Optional: set the module (pixel) size for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode as a BMP image
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"GS1 QR code saved to: {outputPath}");
    }
}