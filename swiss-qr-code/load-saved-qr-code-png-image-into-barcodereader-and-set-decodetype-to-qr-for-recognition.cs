// Title: Load and Decode a QR Code Image Using BarCodeReader
// Description: Demonstrates loading a previously saved QR Code PNG file and decoding it with Aspose.BarCode's BarCodeReader.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, showing how to read barcodes from image files. It uses the BarCodeReader class with the DecodeType enumeration to specify the symbology (QR). Typical use cases include scanning saved barcode images for data extraction in batch processing or automated workflows. Developers often need to generate a barcode, save it, and later decode it without user interaction.
// Prompt: Load a saved QR Code PNG image into BarCodeReader and set DecodeType to QR for recognition.
// Tags: qr, barcode, recognition, decode, aspnet, aspose.barcode, png, example

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a QR code image (if not already present) and then reads it using BarCodeReader.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates a QR code PNG file if missing and decodes it.
    /// </summary>
    static void Main()
    {
        // Define the path for the temporary QR code image.
        string imagePath = Path.Combine(Path.GetTempPath(), "sample_qr.png");

        // If the image does not exist, generate a QR code and save it as PNG.
        if (!File.Exists(imagePath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello Aspose"))
            {
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // Verify that the image file now exists; if not, report and exit.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("QR code image not found.");
            return;
        }

        // Create a BarCodeReader for the image, specifying QR as the decode type.
        using (var reader = new BarCodeReader(imagePath, DecodeType.QR))
        {
            // Read all barcodes found in the image.
            var results = reader.ReadBarCodes();

            // Output each detected barcode's type and decoded text.
            foreach (var result in results)
            {
                Console.WriteLine($"Type: {result.CodeTypeName}, Text: {result.CodeText}");
            }
        }
    }
}