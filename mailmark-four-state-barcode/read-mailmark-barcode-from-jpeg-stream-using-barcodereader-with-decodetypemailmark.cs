// Title: Read Mailmark barcode from JPEG stream using BarCodeReader
// Description: Demonstrates generating a Mailmark 4‑state barcode, saving it to a JPEG memory stream, and then reading and decoding it with BarCodeReader.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of ComplexBarcodeGenerator to create Mailmark barcodes and BarCodeReader with DecodeType.Mailmark to detect and decode them from image streams. Developers working with postal automation, logistics, or any scenario requiring Mailmark barcode processing can use these APIs to embed, extract, and interpret barcode data efficiently.
// Prompt: Read a Mailmark barcode from a JPEG stream using BarCodeReader with DecodeType.Mailmark.
// Tags: mailmark, barcode, read, jpeg, aspose.barcode, complexbarcode, generation, recognition

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that generates a Mailmark barcode, stores it in a JPEG memory stream,
/// and then reads and decodes the barcode using Aspose.BarCode APIs.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates, saves, reads, and decodes a Mailmark barcode.
    /// </summary>
    static void Main()
    {
        // Create an in‑memory stream to hold the generated JPEG image
        using (var memoryStream = new MemoryStream())
        {
            // Define the Mailmark codetext with required fields
            var mailmark = new MailmarkCodetext
            {
                Format = 4,
                VersionID = 1,
                Class = "0",
                SupplychainID = 384224,
                ItemID = 16563762,
                DestinationPostCodePlusDPS = "EF61AH8T "
            };

            // Generate the Mailmark barcode image and write it to the memory stream
            using (var generator = new ComplexBarcodeGenerator(mailmark))
            {
                // Set the X‑dimension (module size) in pixels for better readability
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Save(memoryStream, BarCodeImageFormat.Jpeg);
            }

            // Reset stream position to the beginning before reading
            memoryStream.Position = 0;

            // Initialize BarCodeReader to detect Mailmark barcodes in the JPEG stream
            using (var reader = new BarCodeReader(memoryStream, DecodeType.Mailmark))
            {
                // Attempt to read all barcodes from the stream
                var results = reader.ReadBarCodes();

                // Verify that at least one Mailmark barcode was found
                if (results.Length == 0)
                {
                    Console.WriteLine("No Mailmark barcode detected.");
                    return;
                }

                // Decode the raw Mailmark codetext into a strongly‑typed object
                var decoded = ComplexCodetextReader.TryDecodeMailmark(results[0].CodeText);
                if (decoded == null)
                {
                    Console.WriteLine("Failed to decode Mailmark codetext.");
                    return;
                }

                // Output the decoded Mailmark fields to the console
                Console.WriteLine($"Format: {decoded.Format}");
                Console.WriteLine($"VersionID: {decoded.VersionID}");
                Console.WriteLine($"Class: {decoded.Class}");
                Console.WriteLine($"SupplychainID: {decoded.SupplychainID}");
                Console.WriteLine($"ItemID: {decoded.ItemID}");
                Console.WriteLine($"DestinationPostCodePlusDPS: {decoded.DestinationPostCodePlusDPS}");
            }
        }
    }
}