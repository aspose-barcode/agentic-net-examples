// Title: Generate QR Code with Structured Append (8 parts) and Parity Byte
// Description: Demonstrates creating a QR code PNG using Aspose.BarCode with structured-append settings, including total count, sequence index, and computed parity byte for data integrity.
// Category-Description: This example belongs to the Aspose.BarCode QR code generation category, showcasing how to configure QR parameters such as X‑dimension, Structured Append (total count, sequence indicator, parity byte) and save the result as PNG. Developers working with multi‑segment QR codes or needing error‑checking payloads can use these API classes (BarcodeGenerator, EncodeTypes, BarCodeImageFormat) to produce compliant barcodes for mobile scanning, inventory, or data exchange scenarios.
// Prompt: Generate a QR PNG with structured-append count eight, sequence index zero and a computed full-payload parity byte.
// Tags: qr, structured-append, parity, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR code PNG with structured‑append configuration using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Computes a parity byte for the payload, configures QR structured‑append parameters, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define the payload text for the QR code
        string codeText = "Sample payload for structured append QR";

        // Compute parity byte by XOR-ing each character's byte value
        byte parity = 0;
        foreach (char c in codeText)
        {
            if (c <= 255)
                parity ^= (byte)c;
            else
                parity ^= (byte)(((byte)c) ^ ((int)c >> 8));
        }

        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_structured_append.png");

        // Initialize BarcodeGenerator with QR type and payload
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Set QR module size (X dimension) in pixels
            gen.Parameters.Barcode.XDimension.Pixels = 4;

            // Configure structured‑append: total parts, sequence index, parity byte
            gen.Parameters.Barcode.QR.StructuredAppend.TotalCount = 8;
            gen.Parameters.Barcode.QR.StructuredAppend.SequenceIndicator = 0;
            gen.Parameters.Barcode.QR.StructuredAppend.ParityByte = parity;

            // Save the generated barcode as PNG
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform user of saved file location
        Console.WriteLine($"QR code saved to {outputPath}");
    }
}