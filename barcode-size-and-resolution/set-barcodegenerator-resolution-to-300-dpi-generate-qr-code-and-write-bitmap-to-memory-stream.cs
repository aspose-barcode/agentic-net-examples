// Title: Generate QR Code Bitmap with 300 DPI Resolution and Save to MemoryStream
// Description: Demonstrates how to configure Aspose.BarCode's BarcodeGenerator to produce a QR code at 300 dpi, render it as a bitmap, and write the image to a memory stream.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating the use of BarcodeGenerator, its Parameters property, and the Aspose.Drawing bitmap handling to create high‑resolution barcodes. Typical scenarios include generating QR codes for web links, embedding them in PDFs, or transmitting them over network streams. Developers often need to adjust resolution, choose a symbology, and output the result to a stream for further processing.
// Prompt: Set BarcodeGenerator resolution to 300 dpi, generate QR code, and write bitmap to memory stream.
// Tags: qr code, resolution, bitmap, memory stream, aspose.barcode, barcode generation, image output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a QR code bitmap at 300 dpi and writes it to a memory stream.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Configures the generator, creates the bitmap, and saves it to a <see cref="MemoryStream"/>.
    /// </summary>
    static void Main()
    {
        // Initialize the barcode generator for QR code with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "https://example.com"))
        {
            // Set the image resolution to 300 dots per inch.
            generator.Parameters.Resolution = 300f;

            // Generate the barcode as a bitmap image.
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Create a memory stream to hold the PNG data.
                using (var memoryStream = new MemoryStream())
                {
                    // Save the bitmap to the stream in PNG format.
                    bitmap.Save(memoryStream, ImageFormat.Png);

                    // Output the size of the generated stream for verification.
                    Console.WriteLine($"QR code bitmap generated. Stream length: {memoryStream.Length} bytes.");
                }
            }
        }
    }
}