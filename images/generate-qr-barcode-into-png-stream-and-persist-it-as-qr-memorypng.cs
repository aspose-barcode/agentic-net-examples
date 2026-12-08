// Title: Generate QR Code and Save to PNG File from Memory Stream
// Description: Demonstrates creating a QR barcode using Aspose.BarCode, writing it to a memory stream, and persisting the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.QR to produce QR code images. Typical use cases include creating QR codes for URLs, contact info, or product data and saving them to various formats such as PNG, JPEG, or BMP. Developers often need to generate barcodes in-memory before writing to files, databases, or sending over network streams.
// Prompt: Generate a QR barcode into a PNG stream and persist it as "qr_memory.png".
// Tags: qr, barcode, generation, png, memorystream, aspose.barcode, encode-types.qr

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR barcode, saving it to a memory stream, and writing the PNG image to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the QR barcode and saves it as "qr_memory.png".
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the text to encode in the QR code
        string codeText = "Hello QR";

        // Initialize the barcode generator with QR symbology
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Create a memory stream to hold the generated image
            using (MemoryStream memoryStream = new MemoryStream())
            {
                // Save the barcode image to the memory stream in PNG format
                generator.Save(memoryStream, BarCodeImageFormat.Png);
                // Reset stream position to the beginning before reading
                memoryStream.Position = 0;

                // Open a file stream to write the PNG file
                using (FileStream fileStream = new FileStream("qr_memory.png", FileMode.Create, FileAccess.Write))
                {
                    // Copy the memory stream contents to the file stream
                    memoryStream.CopyTo(fileStream);
                }
            }
        }
    }
}