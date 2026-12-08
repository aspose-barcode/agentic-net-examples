// Title: Identify QR Code Structured Append Metadata Using Aspose.BarCode
// Description: Demonstrates how to generate multi‑segment QR codes with structured‑append information, then read and display that metadata from the images.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, focusing on QR code structured‑append operations. It shows how to use BarcodeGenerator to embed StructuredAppend parameters (total count, sequence indicator, parity byte) and how to retrieve them via BarCodeReader and the QrExtendedParameters API. Developers working with multi‑segment QR codes can use this pattern to assemble large messages across several symbols and verify the appended data during decoding.
// Prompt: Identify QR Code structured‑append metadata using QrExtendedParameters for multi‑segment QR codes in images.
// Tags: qr code, structured append, barcode generation, barcode recognition, aspose.barcode, qrextendedparameters, multi segment

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates QR code images with Structured Append metadata, reads them back,
/// and displays the extended QR parameters using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates temporary QR images, embeds structured‑append data,
    /// reads the images, prints the metadata, and cleans up temporary files.
    /// </summary>
    static void Main(string[] args)
    {
        // Create a temporary folder for sample QR code images
        string tempDir = Path.Combine(Path.GetTempPath(), "QrStructuredAppend_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Sample messages for two QR code segments
        string[] messages = { "First segment data", "Second segment data" };
        int totalCount = messages.Length;

        // Calculate parity byte (XOR of UTF-16BE encoded bytes) for Structured Append
        byte parity = 0;
        foreach (string msg in messages)
        {
            foreach (char ch in msg)
            {
                int val = ch;
                byte low = (byte)(val & 0xFF);
                byte high = (byte)((val >> 8) & 0xFF);
                parity ^= (val <= 255) ? low : (byte)(low ^ high);
            }
        }

        // Generate QR code images with structured‑append metadata
        for (int i = 0; i < totalCount; i++)
        {
            using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.QR, messages[i]))
            {
                gen.Parameters.Barcode.XDimension.Pixels = 4;
                gen.Parameters.Barcode.QR.StructuredAppend.TotalCount = totalCount;
                gen.Parameters.Barcode.QR.StructuredAppend.SequenceIndicator = i;
                gen.Parameters.Barcode.QR.StructuredAppend.ParityByte = parity;

                string filePath = Path.Combine(tempDir, $"qr_{i}.png");
                gen.Save(filePath, BarCodeImageFormat.Png);
            }
        }

        // Read each generated QR code and output structured‑append metadata
        string[] files = Directory.GetFiles(tempDir, "*.png");
        foreach (string file in files)
        {
            if (!File.Exists(file))
                continue;

            using (BarCodeReader reader = new BarCodeReader(file, DecodeType.QR))
            {
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    Console.WriteLine($"File: {Path.GetFileName(file)}");
                    Console.WriteLine($"CodeType: {result.CodeTypeName}");
                    Console.WriteLine($"CodeText: {result.CodeText}");

                    var qrExt = result.Extended.QR;
                    Console.WriteLine($"BarCodesQuantity: {qrExt.StructuredAppendModeBarCodesQuantity}");
                    Console.WriteLine($"BarCodeIndex: {qrExt.StructuredAppendModeBarCodeIndex}");
                    Console.WriteLine($"ParityData: {qrExt.StructuredAppendModeParityData}");
                    Console.WriteLine();
                }
            }
        }

        // Clean up temporary files (optional)
        try
        {
            foreach (string file in files)
            {
                File.Delete(file);
            }
            Directory.Delete(tempDir);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }
}