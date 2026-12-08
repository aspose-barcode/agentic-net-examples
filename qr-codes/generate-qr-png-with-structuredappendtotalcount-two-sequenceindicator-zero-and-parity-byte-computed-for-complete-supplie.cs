// Title: Generate QR Code with Structured Append Settings
// Description: Demonstrates creating a QR code PNG using Aspose.BarCode with Structured Append parameters (total count, sequence indicator, parity byte) for a given payload.
// Category-Description: This example belongs to the Aspose.BarCode QR code generation category. It showcases the use of BarcodeGenerator, EncodeTypes, and QR StructuredAppend properties to produce QR symbols that can be split across multiple symbols. Developers often need to split large data into several QR codes while preserving order and integrity; Structured Append provides total count, sequence indicator, and a parity byte to achieve this.
// Prompt: Generate a QR PNG with StructuredAppend.TotalCount two, SequenceIndicator zero and a parity byte computed for the complete supplied payload.
// Tags: qr, structuredappend, png, aspose.barcode, barcode-generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a QR code PNG with Structured Append settings using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a QR code with Structured Append total count, sequence indicator, and parity byte.
    /// </summary>
    static void Main()
    {
        // Define the payload that will be encoded into the QR code.
        string payload = "Sample payload for QR Structured Append";

        // Compute the parity byte as the XOR of all UTF-16BE bytes of the payload.
        byte parity = 0;
        foreach (char ch in payload)
        {
            if (ch <= 255)
            {
                // Single-byte character: XOR directly.
                parity ^= (byte)ch;
            }
            else
            {
                // Multi-byte character: XOR both high and low bytes.
                parity ^= (byte)((ch & 0xFF) ^ ((ch >> 8) & 0xFF));
            }
        }

        // Determine a temporary file path for the generated PNG image.
        string outputPath = Path.Combine(Path.GetTempPath(), "QrStructuredAppend.png");

        // Create and configure the barcode generator for a QR code.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.QR, payload))
        {
            // Set the module (pixel) size of the QR code.
            gen.Parameters.Barcode.XDimension.Pixels = 4;

            // Configure Structured Append parameters.
            gen.Parameters.Barcode.QR.StructuredAppend.TotalCount = 2;          // Total number of QR symbols in the sequence.
            gen.Parameters.Barcode.QR.StructuredAppend.SequenceIndicator = 0; // Index of this symbol (zero‑based).
            gen.Parameters.Barcode.QR.StructuredAppend.ParityByte = parity;   // Parity byte calculated from the full payload.

            // Save the QR code as a PNG image.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved.
        Console.WriteLine($"QR code saved to: {outputPath}");
    }
}