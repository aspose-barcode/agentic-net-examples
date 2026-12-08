// Title: Mailmark Type L barcode generation, decoding, and Format extraction
// Description: This example generates a Mailmark Type L barcode, saves it as a PNG image, reads and decodes it using Aspose.BarCode's BarCodeReader with DecodeType.Mailmark, parses the complex codetext, and writes the extracted Format property to a text file.
// Category-Description: Demonstrates Aspose.BarCode operations for complex barcode generation and recognition, focusing on Mailmark symbology. It showcases the use of ComplexBarcodeGenerator, BarCodeReader, and ComplexCodetextReader to handle logistics‑related barcodes, a common requirement for shipping and supply‑chain applications. Developers can reference this pattern when they need to create, read, and process Mailmark data programmatically.
// Prompt: Load PNG Type L barcode, decode with BarCodeReader DecodeType.Mailmark, parse via ComplexCodetextReader.TryDecodeMailmark, extract Format property, and write to text file.
// Tags: mailmark, barcode, generation, recognition, complexbarcode, png, format, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Program demonstrating Mailmark barcode generation, decoding, and extraction of the Format property.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Mailmark Type L barcode, saves it, reads it back, parses the codetext, and writes the Format value to a file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the demo files
        string tempDir = Path.Combine(Path.GetTempPath(), "MailmarkDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define paths for the generated image and the output text file
        string imagePath = Path.Combine(tempDir, "mailmark.png");
        string outputPath = Path.Combine(tempDir, "format.txt");

        // -------------------------------------------------
        // Generate a Mailmark Type L barcode
        // -------------------------------------------------
        MailmarkCodetext mailmark = new MailmarkCodetext
        {
            Format = 4,               // 4‑state Mailmark
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // Use ComplexBarcodeGenerator to create the barcode image
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // -------------------------------------------------
        // Read and decode the Mailmark barcode
        // -------------------------------------------------
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            var results = reader.ReadBarCodes();
            if (results.Length == 0)
            {
                Console.WriteLine("No Mailmark barcode detected.");
                return;
            }

            // Extract the raw codetext from the first detected barcode
            string codeText = results[0].CodeText;

            // Parse the complex Mailmark codetext into a strongly‑typed object
            MailmarkCodetext decoded = ComplexCodetextReader.TryDecodeMailmark(codeText);
            if (decoded == null)
            {
                Console.WriteLine("Failed to parse Mailmark codetext.");
                return;
            }

            // -------------------------------------------------
            // Write the Format property to a text file
            // -------------------------------------------------
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine(decoded.Format);
            }

            Console.WriteLine($"Mailmark Format value ({decoded.Format}) written to: {outputPath}");
        }
    }
}