// Title: Macro PDF417 Barcode with Optional Metadata and CCITT-16 Checksum
// Description: Demonstrates how to configure Macro PDF417 optional metadata fields, compute a CCITT‑16 checksum for source data, generate the barcode, and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on Macro PDF417 symbology. It shows how to use the BarcodeGenerator class, set PDF417 macro parameters such as MacroPdf417FileName and MacroPdf417Checksum, compute a CRC‑16‑CCITT checksum, and export the result to a PNG file. Developers working with macro PDF417 barcodes for document linking or batch processing can use this pattern.
// Prompt: Configure Macro PDF417 optional metadata MacroPdf417FileName and MacroPdf417Checksum, generate barcode, and save PNG. Use the CCITT-16 checksum for the supplied complete source bytes.
// Tags: macro pdf417, checksum, ccitt-16, barcode generation, png, aspose.barcode, optional metadata

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates a Macro PDF417 barcode, sets optional macro metadata, computes a CCITT‑16 checksum,
/// and saves the barcode as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation and file output.
    /// </summary>
    static void Main()
    {
        // Define the data that will be encoded in the Macro PDF417 barcode.
        string codeText = "SampleData";

        // Convert the data to UTF‑8 bytes for checksum calculation.
        byte[] sourceBytes = Encoding.UTF8.GetBytes(codeText);

        // Compute the CCITT‑16 (CRC‑16‑CCITT) checksum of the source bytes.
        int checksum = ComputeCrc16Ccitt(sourceBytes);

        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MacroPdf417Optional.png");

        // Create a barcode generator for the Macro PDF417 symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.MacroPdf417, codeText))
        {
            // Optional: set the module (X) dimension to control barcode size.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Assign optional macro metadata fields.
            generator.Parameters.Barcode.Pdf417.MacroPdf417FileName = "file01";
            generator.Parameters.Barcode.Pdf417.MacroPdf417Checksum = checksum;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user about the generated file and checksum.
        Console.WriteLine($"Barcode saved to: {outputPath}");
        Console.WriteLine($"Computed CCITT-16 checksum: {checksum}");
    }

    // Computes CRC-16-CCITT (polynomial 0x1021, initial value 0xFFFF)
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