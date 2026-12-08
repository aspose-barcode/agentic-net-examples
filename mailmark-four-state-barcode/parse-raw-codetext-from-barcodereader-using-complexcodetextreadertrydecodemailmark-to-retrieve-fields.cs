// Title: Parse Mailmark Codetext from QR Barcode using ComplexCodetextReader
// Description: Demonstrates encoding a Mailmark 4‑state codetext into a QR barcode, reading it back, and parsing the raw CodeText with ComplexCodetextReader.TryDecodeMailmark to extract individual fields.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, focusing on complex barcode types such as Mailmark. It showcases the use of BarcodeGenerator, BarCodeReader, and ComplexCodetextReader to create a barcode, decode it, and interpret its structured data. Developers working with postal or logistics solutions often need to embed and retrieve detailed information from Mailmark symbols, making this pattern a common requirement.
// Prompt: Parse raw CodeText from BarCodeReader using ComplexCodetextReader.TryDecodeMailmark to retrieve fields.
// Tags: mailmark, qr, barcode, generation, recognition, complexcodetext, parsing, csharp

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Mailmark barcode, reads it back, and parses its codetext.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Encodes a Mailmark codetext into a QR code, decodes it,
    /// and extracts the individual Mailmark fields using ComplexCodetextReader.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // 1. Build a Mailmark 4‑state codetext object with valid values.
        // ------------------------------------------------------------
        var mailmark = new MailmarkCodetext
        {
            Format = 4,
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // ------------------------------------------------------------
        // 2. Retrieve the raw codetext string that will be encoded.
        // ------------------------------------------------------------
        string rawMailmarkCodeText = mailmark.GetConstructedCodetext();

        // ------------------------------------------------------------
        // 3. Encode the raw Mailmark codetext into a QR barcode.
        // ------------------------------------------------------------
        using (var qrGenerator = new BarcodeGenerator(EncodeTypes.QR, rawMailmarkCodeText))
        {
            // Set a reasonable module size for the generated image.
            qrGenerator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode to a memory stream in PNG format.
            using (var ms = new MemoryStream())
            {
                qrGenerator.Save(ms, BarCodeImageFormat.Png);
                ms.Position = 0; // Reset stream position for reading.

                // ------------------------------------------------------------
                // 4. Read the QR barcode from the memory stream to obtain the raw CodeText.
                // ------------------------------------------------------------
                using (var reader = new BarCodeReader(ms, DecodeType.QR))
                {
                    var results = reader.ReadBarCodes();

                    // Verify that a barcode was detected.
                    if (results.Length == 0)
                    {
                        Console.WriteLine("No barcode detected.");
                        return;
                    }

                    // Extract the CodeText from the first detected barcode.
                    string extractedCodeText = results[0].CodeText;

                    // ------------------------------------------------------------
                    // 5. Parse the extracted Mailmark codetext into its component fields.
                    // ------------------------------------------------------------
                    MailmarkCodetext parsed = ComplexCodetextReader.TryDecodeMailmark(extractedCodeText);
                    if (parsed == null)
                    {
                        Console.WriteLine("Failed to decode Mailmark codetext.");
                        return;
                    }

                    // ------------------------------------------------------------
                    // 6. Output the parsed Mailmark fields to the console.
                    // ------------------------------------------------------------
                    Console.WriteLine($"Format: {parsed.Format}");
                    Console.WriteLine($"VersionID: {parsed.VersionID}");
                    Console.WriteLine($"Class: {parsed.Class}");
                    Console.WriteLine($"SupplychainID: {parsed.SupplychainID}");
                    Console.WriteLine($"ItemID: {parsed.ItemID}");
                    Console.WriteLine($"DestinationPostCodePlusDPS: {parsed.DestinationPostCodePlusDPS}");
                }
            }
        }
    }
}