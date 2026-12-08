// Title: Custom Colored QR Code Generation and Comparison
// Description: Shows how to generate QR barcodes with different foreground and background colors, save them to memory, and programmatically compare the resulting images.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, illustrating the use of BarcodeGenerator, BarCodeReader, and related parameter classes to customize visual appearance. Developers often need to apply brand colors to barcodes and verify that visual changes do not affect data encoding. The snippet demonstrates typical workflows for color customization, image output, and validation via decoding.
// Prompt: Apply different custom colors to the same barcode type and compare visual differences programmatically.
// Tags: barcode symbology, color customization, image comparison, qr, generation, recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating QR barcodes with custom colors, comparing the resulting images,
/// and verifying that the encoded data remains unchanged.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates two QR codes with different color schemes,
    /// compares their binary representations, and decodes one to confirm the encoded text.
    /// </summary>
    static void Main()
    {
        string codeText = "Sample123";

        // Create first QR barcode: black bars on white background
        using (var gen1 = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            gen1.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            gen1.Parameters.BackColor = Aspose.Drawing.Color.White;

            using (var ms1 = new MemoryStream())
            {
                // Save first barcode image to memory stream as PNG
                gen1.Save(ms1, BarCodeImageFormat.Png);
                byte[] img1 = ms1.ToArray();

                // Create second QR barcode: red bars on yellow background
                using (var gen2 = new BarcodeGenerator(EncodeTypes.QR, codeText))
                {
                    gen2.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Red;
                    gen2.Parameters.BackColor = Aspose.Drawing.Color.Yellow;

                    using (var ms2 = new MemoryStream())
                    {
                        // Save second barcode image to memory stream as PNG
                        gen2.Save(ms2, BarCodeImageFormat.Png);
                        byte[] img2 = ms2.ToArray();

                        // Compare the two images byte‑by‑byte
                        bool areDifferent = img1.Length != img2.Length || !AreArraysEqual(img1, img2);
                        Console.WriteLine(areDifferent
                            ? "Barcodes differ in color as expected."
                            : "Barcodes are identical (unexpected).");

                        // Verify that both barcodes encode the same text by decoding the first image
                        using (var reader = new BarCodeReader(new MemoryStream(img1), DecodeType.QR))
                        {
                            var results = reader.ReadBarCodes();
                            if (results.Length > 0)
                            {
                                Console.WriteLine($"Decoded text: {results[0].CodeText}");
                            }
                        }
                    }
                }
            }
        }
    }

    /// <summary>
    /// Compares two byte arrays for equality.
    /// </summary>
    /// <param name="a">First byte array.</param>
    /// <param name="b">Second byte array.</param>
    /// <returns>True if arrays are equal; otherwise, false.</returns>
    static bool AreArraysEqual(byte[] a, byte[] b)
    {
        if (a.Length != b.Length) return false;
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] != b[i]) return false;
        }
        return true;
    }
}