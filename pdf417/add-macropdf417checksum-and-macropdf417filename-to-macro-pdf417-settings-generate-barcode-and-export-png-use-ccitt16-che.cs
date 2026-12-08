// Title: Generate Macro PDF417 barcode with custom checksum and filename, export as PNG
// Description: Demonstrates how to compute a CCITT‑16 checksum, assign it and a file name to Macro PDF417 settings, generate the barcode and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It shows how to work with the Pdf417 family, specifically the MacroPdf417 variant, by configuring macro‑specific properties such as MacroPdf417Checksum and MacroPdf417FileName. Developers creating multi‑segment PDF417 barcodes for document tracking or data linking can use these APIs to embed custom metadata and verify integrity.
// Prompt: Add MacroPdf417Checksum and MacroPdf417FileName to Macro PDF417 settings, generate barcode, and export PNG. Use the CCITT-16 checksum for the supplied complete source bytes.
// Tags: macro pdf417, checksum, png, barcode generation, aspose.barcode

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a Macro PDF417 barcode with a custom checksum and file name,
/// then saves the barcode as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Computes a CRC‑16‑CCITT checksum, configures Macro PDF417 settings,
    /// generates the barcode, and writes it to a PNG file.
    /// </summary>
    static void Main()
    {
        // Prepare sample source bytes that will be used for checksum calculation.
        byte[] sourceBytes = Encoding.UTF8.GetBytes("Complete source data for checksum");

        // Compute the CCITT‑16 checksum for the source bytes.
        ushort checksum = ComputeCrc16Ccitt(sourceBytes);

        // Create a BarcodeGenerator for the MacroPdf417 symbology with sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.MacroPdf417, "SampleData"))
        {
            // Set visual parameters: X‑dimension (module width) and number of columns.
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Parameters.Barcode.Pdf417.Columns = 4;

            // Assign macro‑specific fields: file name and the previously computed checksum.
            generator.Parameters.Barcode.Pdf417.MacroPdf417FileName = "sample.txt";
            generator.Parameters.Barcode.Pdf417.MacroPdf417Checksum = checksum;

            // Define the output path for the PNG image.
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MacroPdf417.png");

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
            Console.WriteLine($"Barcode saved to {outputPath}");
        }
    }

    // CRC-16-CCITT (poly 0x1021, init 0xFFFF)
    private static ushort ComputeCrc16Ccitt(byte[] data)
    {
        const ushort polynomial = 0x1021;
        ushort crc = 0xFFFF;

        foreach (byte b in data)
        {
            crc ^= (ushort)(b << 8);
            for (int i = 0; i < 8; i++)
            {
                if ((crc & 0x8000) != 0)
                    crc = (ushort)((crc << 1) ^ polynomial);
                else
                    crc <<= 1;
            }
        }
        return crc;
    }
}