// Title: Generate QR Code with Structured Append (Part 3)
// Description: Demonstrates creating a QR Code using Aspose.BarCode with Structured Append parameters, computing the parity byte from the message, and saving the image as PNG.
// Category-Description: This example belongs to the Aspose.BarCode QR Code generation category, focusing on Structured Append functionality. It shows how to set total symbol count, sequence indicator, and parity byte using the BarcodeGenerator and QR parameters. Developers working with multi-part QR codes can use this pattern to split data across several symbols while maintaining correct ordering and error detection.
// Prompt: Generate QR Code Structured Append total count 3, sequence 2, text "Part3", save to "qr_sa_part3.png". Use the parity byte computed from the complete supplied message.
// Tags: qr code, structured append, parity byte, png, aspose.barcode, barcode generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR Code with Structured Append using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the QR Code, computes parity, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define the text for this part of the structured QR code
        string text = "Part3";

        // Compute the parity byte by XOR-ing each character's byte values
        byte parity = 0;
        foreach (char ch in text)
        {
            if (ch <= 255)
                parity ^= (byte)ch;
            else
            {
                parity ^= (byte)ch;
                parity ^= (byte)((int)ch >> 8);
            }
        }

        // Initialize the barcode generator with QR encode type and the text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, text))
        {
            // Set Structured Append parameters: total count, sequence indicator, and parity byte
            generator.Parameters.Barcode.QR.StructuredAppend.TotalCount = 3;
            generator.Parameters.Barcode.QR.StructuredAppend.SequenceIndicator = 2;
            generator.Parameters.Barcode.QR.StructuredAppend.ParityByte = parity;

            // Save the generated QR code image to a PNG file
            generator.Save("qr_sa_part3.png", BarCodeImageFormat.Png);
        }
    }
}