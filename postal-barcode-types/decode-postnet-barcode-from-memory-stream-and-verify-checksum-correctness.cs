// Title: Decode Postnet barcode from memory stream and validate checksum
// Description: Generates a Postnet barcode, loads it from a MemoryStream, decodes it, and verifies the checksum.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It demonstrates how to use BarcodeGenerator to create a barcode, BarCodeReader to decode it, and how to enable checksum validation. Developers working with postal barcodes often need to generate printable images, read them back from streams, and ensure data integrity via checksum checks.
// Prompt: Decode a Postnet barcode from a memory stream and verify checksum correctness.
// Tags: postnet, barcode, decode, checksum, memory-stream, aspose.barcode, generation, recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates decoding a Postnet barcode from a memory stream and verifying its checksum.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a Postnet barcode, reads it from a stream,
    /// decodes it, and prints checksum validation results.
    /// </summary>
    static void Main()
    {
        // Generate a Postnet barcode and store it in a memory stream.
        using (var barcodeStream = new MemoryStream())
        {
            // Create a generator for the Postnet symbology with the specified data.
            using (var generator = new BarcodeGenerator(EncodeTypes.Postnet, "1159628792"))
            {
                // Set the X-dimension (module width) to 3 pixels for better readability.
                generator.Parameters.Barcode.XDimension.Pixels = 3;

                // Save the generated barcode as a PNG image into the memory stream.
                generator.Save(barcodeStream, BarCodeImageFormat.Png);
            }

            // Reset the stream position to the beginning before reading.
            barcodeStream.Position = 0;

            // Initialize a barcode reader for the Postnet symbology using the memory stream.
            using (var reader = new BarCodeReader(barcodeStream, DecodeType.Postnet))
            {
                // Enable default checksum validation (checks the checksum if present).
                reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;

                bool anyFound = false;

                // Iterate through all detected barcodes in the stream.
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    anyFound = true;

                    // Output basic barcode information.
                    Console.WriteLine($"CodeType: {result.CodeTypeName}");
                    Console.WriteLine($"CodeText: {result.CodeText}");

                    // Output the result of checksum validation.
                    Console.WriteLine($"Checksum Valid: {result.Extended.OneD.CheckSum}");
                }

                // Inform the user if no barcode was detected.
                if (!anyFound)
                {
                    Console.WriteLine("No barcode detected.");
                }
            }
        }
    }
}