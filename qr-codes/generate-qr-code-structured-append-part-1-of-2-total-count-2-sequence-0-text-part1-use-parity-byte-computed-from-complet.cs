// Title: Generate QR Code Structured Append Part 1
// Description: Demonstrates creating the first segment of a QR Code using Structured Append and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode QR code generation category, showcasing the use of BarcodeGenerator, QR encoding settings, and Structured Append parameters. Developers often need to split large messages across multiple QR symbols; this snippet illustrates configuring total count, sequence indicator, and parity byte for reliable reconstruction.
// Prompt: Generate QR Code Structured Append part 1 of 2, total count 2, sequence 0, text "Part1". Use the parity byte computed from the complete supplied message.
// Tags: qr code, structured append, barcode generation, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates the first part of a QR Code using Structured Append.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates QR Code part 1 and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Prepare the text for this part of the Structured Append message.
        string partText = "Part1";

        // Compute the parity byte required for Structured Append validation.
        byte parity = ComputeParity(partText);

        // Determine the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "QrStructuredAppendPart1.png");

        // Create a QR Code generator with the specified text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, partText))
        {
            // Set the size of each QR module (pixel dimension).
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Enable ECI encoding (UTF-8) to correctly handle Unicode characters.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Configure Structured Append settings:
            // - TotalCount: total number of QR symbols in the sequence.
            // - SequenceIndicator: zero‑based index of this symbol.
            // - ParityByte: parity calculated from the full message.
            generator.Parameters.Barcode.QR.StructuredAppend.TotalCount = 2;
            generator.Parameters.Barcode.QR.StructuredAppend.SequenceIndicator = 0;
            generator.Parameters.Barcode.QR.StructuredAppend.ParityByte = parity;

            // Save the generated QR Code image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved.
        Console.WriteLine($"QR Code part 1 saved to: {outputPath}");
    }

    /// <summary>
    /// Computes the parity byte for Structured Append by XOR‑ing each character's byte representation.
    /// </summary>
    /// <param name="text">The text to compute parity for.</param>
    /// <returns>The computed parity byte.</returns>
    static byte ComputeParity(string text)
    {
        byte parity = 0;
        foreach (char ch in text)
        {
            // For characters within the 0‑255 range, use the byte directly; otherwise combine low and high bytes.
            parity ^= (ch <= 255) ? (byte)ch : (byte)(((byte)ch) ^ (byte)((int)ch >> 8));
        }
        return parity;
    }
}