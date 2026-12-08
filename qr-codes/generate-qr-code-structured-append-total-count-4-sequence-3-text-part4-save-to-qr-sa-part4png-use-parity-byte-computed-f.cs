// Title: Generate QR Code with Structured Append (Part 4)
// Description: This example creates a QR Code using Structured Append to represent the fourth segment of a multi-part message and saves it as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode QR code generation with Structured Append, a feature that splits a long message across multiple QR symbols. The example uses BarcodeGenerator, EncodeTypes.QR, and QR parameters such as TotalCount, SequenceIndicator, and ParityByte. Typical use cases include encoding large data sets, vCard parts, or segmented URLs where developers need to combine several QR codes into a single logical message.
// Prompt: Generate QR Code Structured Append total count 4, sequence 3, text "Part4", save to "qr_sa_part4.png". Use the parity byte computed from the complete supplied message.
// Tags: qr code, structured append, barcode generation, png, aspose.barcode, csharp

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a QR Code with Structured Append using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the QR Code part, computes parity, and saves the image.
    /// </summary>
    static void Main()
    {
        // Text for this part of the Structured Append sequence
        string codeText = "Part4";

        // Calculate parity byte (XOR of UTF-16BE bytes of the full message)
        byte parity = 0;
        foreach (char ch in codeText)
        {
            // For characters within single byte range
            if (ch <= 255)
                parity ^= (byte)ch;
            else
                // For characters requiring two bytes, XOR both high and low bytes
                parity ^= (byte)((byte)ch ^ ((int)ch >> 8));
        }

        // Initialize the barcode generator for QR code with the part text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Set module size (pixel dimension)
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Configure Structured Append parameters
            generator.Parameters.Barcode.QR.StructuredAppend.TotalCount = 4;          // total number of parts
            generator.Parameters.Barcode.QR.StructuredAppend.SequenceIndicator = 3; // this part's position (zero‑based)
            generator.Parameters.Barcode.QR.StructuredAppend.ParityByte = parity;   // parity byte for the whole message

            // Save the generated QR code as a PNG file
            generator.Save("qr_sa_part4.png", BarCodeImageFormat.Png);
        }

        // Inform the user that the image has been saved
        Console.WriteLine("QR Code with Structured Append saved to qr_sa_part4.png");
    }
}