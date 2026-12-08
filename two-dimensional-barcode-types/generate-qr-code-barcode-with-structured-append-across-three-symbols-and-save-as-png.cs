// Title: Generate QR Code with Structured Append (3 symbols) and Save as PNG
// Description: Demonstrates how to create a QR Code barcode split across three structured‑append symbols and store each part as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on QR Code creation with Structured Append. It showcases the use of BarcodeGenerator, EncodeTypes.QR, and QR‑specific parameters such as StructuredAppend.TotalCount, SequenceIndicator, and ParityByte. Developers often need to split large data into multiple QR symbols while preserving order and integrity, and this snippet illustrates the typical workflow for that scenario.
// Prompt: Generate a QR Code barcode with structured append across three symbols and save as PNG.
// Tags: qr code,structured append,barcode generation,aspobarcodes,png output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates three QR Code symbols using Structured Append
/// and saves each symbol as a separate PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates an output folder, computes a parity byte,
    /// generates three QR Code parts with Structured Append settings,
    /// and writes each part to a PNG file.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary output directory
        string outputDir = Path.Combine(Path.GetTempPath(), "QrStructuredAppend_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Data fragments to be encoded in separate QR symbols
        string[] messages = new string[]
        {
            "First part of data",
            "Second part of data",
            "Third part of data"
        };

        // Compute a single parity byte for all fragments (required by Structured Append)
        byte parity = ComputeParity(messages);

        // Generate each QR Code part with appropriate Structured Append parameters
        for (int i = 0; i < messages.Length; i++)
        {
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, messages[i]))
            {
                // Set module size (pixel dimension) for the QR code
                generator.Parameters.Barcode.XDimension.Pixels = 4f;

                // Configure Structured Append settings
                generator.Parameters.Barcode.QR.StructuredAppend.TotalCount = messages.Length; // total symbols
                generator.Parameters.Barcode.QR.StructuredAppend.SequenceIndicator = i;       // current symbol index (0‑based)
                generator.Parameters.Barcode.QR.StructuredAppend.ParityByte = parity;        // shared parity byte

                // Build file path and save the QR symbol as PNG
                string filePath = Path.Combine(outputDir, $"qr_part{i}.png");
                generator.Save(filePath, BarCodeImageFormat.Png);
                Console.WriteLine($"Saved QR part {i} to: {filePath}");
            }
        }
    }

    /// <summary>
    /// Calculates the parity byte required for Structured Append by XOR‑ing
    /// all bytes of the provided text fragments.
    /// </summary>
    /// <param name="texts">Array of strings to be encoded.</param>
    /// <returns>Computed parity byte.</returns>
    private static byte ComputeParity(string[] texts)
    {
        byte parity = 0;
        foreach (string text in texts)
        {
            foreach (char ch in text)
            {
                if (ch <= 255)
                {
                    // Single‑byte character
                    parity ^= (byte)ch;
                }
                else
                {
                    // Unicode character split into low and high bytes
                    int val = (int)ch;
                    byte low = (byte)val;
                    byte high = (byte)(val >> 8);
                    parity ^= (byte)(low ^ high);
                }
            }
        }
        return parity;
    }
}