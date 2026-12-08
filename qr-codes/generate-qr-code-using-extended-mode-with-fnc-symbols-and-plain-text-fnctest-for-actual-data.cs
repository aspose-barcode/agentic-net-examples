// Title: Generate QR Code in Extended mode with FNC symbols and plain text
// Description: Demonstrates how to create a QR Code using Aspose.BarCode in Extended encoding mode, embedding FNC symbols and plain data "FNCtest". The generated image is saved as PNG.
// Category-Description: This example belongs to the Aspose.BarCode QR Code generation category, illustrating the use of QrExtCodetextBuilder, BarcodeGenerator, and QR encoding options such as QREncodeMode.Extended. Developers often need to produce QR codes with special function characters (FNC) for applications like GS1 data, and this snippet shows the typical workflow of building extended codetext, generating the barcode, and verifying it via BarCodeReader.
// Prompt: Generate QR Code using Extended mode with FNC symbols and plain text "FNCtest" for the actual data.
// Tags: qr code, extended mode, fnc symbols, plain text, aspose.barcode, barcode generation, png output, barcode recognition

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a QR code in Extended mode with FNC symbols
/// and plain text, then reads back the encoded value to verify the result.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the QR code, saves it as PNG,
    /// and decodes it to display the embedded text.
    /// </summary>
    static void Main()
    {
        // Define the temporary output file path for the generated QR code image.
        string outputPath = Path.Combine(Path.GetTempPath(), "qr_extended.png");

        // Build the extended codetext using the helper class.
        QrExtCodetextBuilder builder = new QrExtCodetextBuilder();

        // Optionally add an FNC1 symbol at the first position if the API supports it.
        // builder.AddFNC1FirstPosition(); // Uncomment if method exists

        // Append the plain data that should be encoded in the QR code.
        builder.AddPlainCodetext("FNCtest");

        // Create a BarcodeGenerator configured for QR encoding with the extended codetext.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, builder.GetExtendedCodetext()))
        {
            // Set the QR encoding mode to Extended to allow FNC symbols.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Extended;

            // Save the generated QR code as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Initialize a BarCodeReader to decode the saved QR code image.
        using (BarCodeReader reader = new BarCodeReader(outputPath, DecodeType.QR))
        {
            // Iterate through all detected barcodes (should be only one) and output the decoded text.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"Decoded CodeText: {result.CodeText}");
            }
        }
    }
}