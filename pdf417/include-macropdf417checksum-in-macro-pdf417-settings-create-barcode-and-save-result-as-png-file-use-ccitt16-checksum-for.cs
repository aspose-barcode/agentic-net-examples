// Title: Generate Macro PDF417 Barcode with CCITT-16 Checksum
// Description: Demonstrates how to compute a CCITT‑16 checksum, assign it to the MacroPdf417Checksum property, generate a Macro PDF417 barcode and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on Macro PDF417 symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and PDF417 macro settings to create multi‑segment barcodes. Developers working with high‑volume data encoding, document tracking, or inventory systems often need to configure macro parameters and custom checksums for reliable scanning.
// Prompt: Include MacroPdf417Checksum in Macro PDF417 settings, create barcode, and save result as PNG file. Use the CCITT-16 checksum for the supplied complete source bytes.
// Tags: macro pdf417, checksum, ccitt-16, barcode generation, png, aspose.barcode, csharp

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Macro PDF417 barcode, applies a CCITT‑16 checksum,
/// and saves the result as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Computes a CRC‑16‑CCITT checksum, configures
    /// Macro PDF417 parameters, generates the barcode, and writes it to disk.
    /// </summary>
    static void Main()
    {
        // Prepare source data whose checksum will be calculated.
        byte[] sourceBytes = Encoding.UTF8.GetBytes("Sample source data for CCITT-16 checksum");

        // Compute the CCITT‑16 checksum for the source bytes.
        int checksum = ComputeCrc16Ccitt(sourceBytes);

        // Determine the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MacroPdf417.png");

        // Create a barcode generator for Macro PDF417 with sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.MacroPdf417, "MacroPDF417 Sample"))
        {
            // Set basic visual parameters (module size).
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure Macro PDF417 specific settings.
            generator.Parameters.Barcode.Pdf417.MacroPdf417FileID = 12345678;   // Unique file identifier.
            generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentID = 1;      // Current segment number.
            generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentsCount = 1; // Total number of segments.
            generator.Parameters.Barcode.Pdf417.MacroPdf417Checksum = checksum; // Apply the computed checksum.

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user about the generated file and the checksum used.
        Console.WriteLine($"Macro PDF417 barcode saved to: {outputPath}");
        Console.WriteLine($"CCITT-16 checksum used: {checksum}");
    }

    // Computes CCITT-16 (CRC-16-CCITT) checksum for the given data.
    private static int ComputeCrc16Ccitt(byte[] data)
    {
        const ushort polynomial = 0x1021;
        ushort crc = 0xFFFF;

        foreach (byte b in data)
        {
            crc ^= (ushort)(b << 8);
            for (int i = 0; i < 8; i++)
            {
                if ((crc & 0x8000) != 0)
                {
                    crc = (ushort)((crc << 1) ^ polynomial);
                }
                else
                {
                    crc <<= 1;
                }
            }
        }

        return crc;
    }
}