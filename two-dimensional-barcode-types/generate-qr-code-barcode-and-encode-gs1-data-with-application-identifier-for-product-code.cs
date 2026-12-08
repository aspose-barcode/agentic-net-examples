// Title: Generate GS1 QR Code with Application Identifier and Decode It
// Description: Demonstrates how to create a GS1 QR barcode that includes an Application Identifier for a product code (GTIN‑14) and then reads the barcode back to retrieve the encoded data.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It shows how to use BarcodeGenerator with EncodeTypes.GS1QR to produce a GS1‑compliant QR code, configure visual parameters, and save the image. It also illustrates using BarCodeReader with DecodeType.GS1QR to decode the generated image. Developers working with product identification, inventory systems, or any scenario requiring GS1 data encoding will find these APIs essential for creating and validating barcodes.
// Prompt: Generate QR Code barcode and encode GS1 data with Application Identifier for product code.
// Tags: qr code,gs1,application identifier,barcode generation,barcode recognition,aspose.barcode,c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a GS1 QR barcode containing a GTIN‑14 Application Identifier,
/// saves it as PNG, and then decodes the image to verify the encoded data.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, saves it, and reads it back.
    /// </summary>
    static void Main()
    {
        // Define GS1 QR code text with Application Identifier (01) for GTIN‑14 and a serial number (21)
        string gs1CodeText = "(01)00123456789012(21)ABC123";

        // Determine the output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1qr.png");

        // -------------------- Barcode Generation --------------------
        // Create a generator for GS1 QR symbology using the defined text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1QR, gs1CodeText))
        {
            // Set the X‑dimension (module size) to 8 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 8f;

            // Save the generated barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Barcode image saved to: {outputPath}");

        // -------------------- Barcode Recognition --------------------
        // Re‑use the same text to generate an in‑memory image for decoding
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1QR, gs1CodeText))
        {
            // Create a reader that works on the generated image and expects GS1 QR format
            using (BarCodeReader reader = new BarCodeReader(generator.GenerateBarCodeImage(), DecodeType.GS1QR))
            {
                // Iterate through all detected barcodes (should be one) and output the decoded text
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    Console.WriteLine($"Decoded CodeText: {result.CodeText}");
                }
            }
        }
    }
}