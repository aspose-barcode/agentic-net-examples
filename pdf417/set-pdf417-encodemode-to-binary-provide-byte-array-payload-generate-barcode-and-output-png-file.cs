// Title: Generate PDF417 Barcode in Binary Mode and Save as PNG
// Description: Demonstrates how to encode a byte array using PDF417's binary mode and save the resulting barcode as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on PDF417 symbology. It shows how to configure the Pdf417EncodeMode, provide raw binary data via SetCodeText, and export the barcode using BarCodeImageFormat. Developers working with high‑density data encoding, such as document management or inventory systems, can use these APIs to create PDF417 barcodes from binary payloads.
// Prompt: Set PDF417 EncodeMode to Binary, provide byte array payload, generate barcode, and output PNG file.
// Tags: pdf417, binary, barcode generation, png, aspose.barcode, encode mode, byte array

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a PDF417 barcode in binary mode from a byte array
/// and saves it as a PNG image file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Pdf417Binary.png");

        // Byte array payload that will be encoded in binary mode.
        byte[] payload = new byte[] { 0xFF, 0xFE, 0xFD, 0xFC, 0xFB, 0xFA, 0xF9 };

        // Initialize the barcode generator for PDF417 symbology.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.Pdf417))
        {
            // Assign the binary payload to the barcode.
            gen.SetCodeText(payload);

            // Set the PDF417 encoding mode to Binary.
            gen.Parameters.Barcode.Pdf417.EncodeMode = Pdf417EncodeMode.Binary;

            // Save the generated barcode as a PNG image.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}