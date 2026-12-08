// Title: Generate QR Code Structured Append Part 2
// Description: Demonstrates creating the second segment of a QR Code using Structured Append and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode QR code generation category, focusing on Structured Append functionality. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to split a message across multiple QR symbols, a common requirement for large data payloads. Developers often need to compute the parity byte and set total count, sequence indicator, and parity to correctly reconstruct the original data.
// Prompt: Generate QR Code Structured Append part 2 of 2, total count 2, sequence 1, text "Part2", save to "qr_sa_part2.png". Use the parity byte computed from the complete supplied message.
// Tags: qr, structured-append, barcode, generation, png, aspose.barcode, encode-types

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating the second part of a QR Code using Structured Append.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Computes the parity byte for the full message and creates the QR Code for part 2.
    /// </summary>
    static void Main()
    {
        // The complete message that will be split across two QR codes.
        string fullMessage = "Part1Part2";

        // Compute the parity byte as XOR of UTF-16BE encoded bytes of the full message.
        byte parity = 0;
        foreach (char ch in fullMessage)
        {
            // For characters within the first 255 code points, use the byte directly.
            if (ch <= 255)
                parity ^= (byte)ch;
            else
                // For characters requiring two bytes, XOR both high and low bytes.
                parity ^= (byte)((ch & 0xFF) ^ ((ch >> 8) & 0xFF));
        }

        // Create a QR Code generator for the second part of the message.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.QR, "Part2"))
        {
            // Configure Structured Append settings.
            gen.Parameters.Barcode.QR.StructuredAppend.TotalCount = 2;          // Total number of QR symbols.
            gen.Parameters.Barcode.QR.StructuredAppend.SequenceIndicator = 1; // Sequence index for this part (0‑based).
            gen.Parameters.Barcode.QR.StructuredAppend.ParityByte = parity;   // Parity byte computed from the full message.

            // Save the generated QR Code as a PNG file.
            gen.Save("qr_sa_part2.png", BarCodeImageFormat.Png);
        }

        Console.WriteLine("QR Code part 2 generated: qr_sa_part2.png");
    }
}