// Title: Generate QR Code Structured Append - Part 1 of 2
// Description: Demonstrates creating the first QR Code in a Structured Append sequence, computing the required parity byte, and saving the image as PNG.
// Category-Description: This example belongs to the Aspose.BarCode QR code generation category, focusing on Structured Append functionality. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to split data across multiple QR symbols. Developers often need to generate multi-part QR codes for larger payloads, requiring correct total count, sequence indicator, and parity byte settings.
// Prompt: Generate QR Code Structured Append part 1 of 2, total count 2, sequence 0, text "Part1", save to "qr_sa_part1.png". Use the parity byte computed from the complete supplied message.
// Tags: qr code,structured append,barcode generation,png,aspose.barcode,encode types

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Program demonstrating QR Code Structured Append part 1 generation using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the first QR Code of a two-part Structured Append sequence,
    /// computes the parity byte from the full message, and saves the image.
    /// </summary>
    static void Main()
    {
        // Text for this part of the Structured Append sequence
        string text = "Part1";

        // Compute parity byte by XOR-ing each character of the complete message
        byte parity = 0;
        foreach (char ch in text)
        {
            parity ^= (byte)ch;
        }

        // Destination file for the generated QR Code image
        string outputPath = "qr_sa_part1.png";

        // Initialize the barcode generator for QR code with the specified text
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.QR, text))
        {
            // Configure Structured Append parameters
            gen.Parameters.Barcode.QR.StructuredAppend.TotalCount = 2;          // total number of QR symbols
            gen.Parameters.Barcode.QR.StructuredAppend.SequenceIndicator = 0; // zero‑based index of this symbol
            gen.Parameters.Barcode.QR.StructuredAppend.ParityByte = parity;   // parity byte calculated earlier

            // Save the QR code image as PNG
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user about the saved file and the computed parity
        Console.WriteLine($"QR Structured Append part 1 saved to {outputPath}. Parity: {parity}");
    }
}