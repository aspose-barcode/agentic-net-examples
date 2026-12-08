// Title: Generate Mailmark Type L barcode, decode it, extract Format and write to file
// Description: This example creates a Mailmark Type L barcode with XDimension 4 pixels, saves it as PNG, reads and decodes it using BarCodeReader, parses the codetext, extracts the Format property, and writes the value to a text file.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition of complex barcodes, specifically Mailmark. It uses ComplexBarcodeGenerator to create a MailmarkCodetext, BarCodeReader with DecodeType.Mailmark to read the image, and ComplexCodetextReader to parse the codetext. Developers working with postal or logistics solutions often need to generate Mailmark barcodes, validate them, and extract metadata such as format, version, or supply‑chain identifiers.
// Prompt: Load PNG Type L barcode XDimension 4, decode via BarCodeReader DecodeType.Mailmark, parse with ComplexCodetextReader.TryDecodeMailmark, extract Format property, and write to text file.
// Tags: mailmark, barcode generation, barcode recognition, complexbarcode, format extraction, csharp, aspose.barcode, png, text file

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating a Mailmark Type L barcode, decoding it, extracting the Format value, and persisting the result.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode image, reads and decodes it, parses the codetext, and writes the Format value to a file.
    /// </summary>
    static void Main()
    {
        // Define temporary file paths for the generated PNG and the output text file
        string imagePath = Path.Combine(Path.GetTempPath(), "MailmarkL.png");
        string outputPath = Path.Combine(Path.GetTempPath(), "MailmarkFormat.txt");

        // Create a Mailmark Type L codetext with specific properties
        MailmarkCodetext mailmarkCode = new MailmarkCodetext
        {
            Format = 4,
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // Generate the barcode image, setting XDimension to 4 pixels
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmarkCode))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was successfully created
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read and decode the Mailmark barcode from the PNG file
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            BarCodeResult[] results = reader.ReadBarCodes();

            // Ensure at least one barcode was detected
            if (results.Length == 0)
            {
                Console.WriteLine("No Mailmark barcode detected.");
                return;
            }

            // Parse the detected codetext into a MailmarkCodetext object
            MailmarkCodetext decoded = ComplexCodetextReader.TryDecodeMailmark(results[0].CodeText);
            if (decoded == null)
            {
                Console.WriteLine("Failed to parse Mailmark codetext.");
                return;
            }

            // Extract the Format property from the parsed codetext
            int formatValue = decoded.Format;

            // Write the extracted Format value to the output text file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine(formatValue);
            }

            Console.WriteLine($"Mailmark Format value ({formatValue}) written to: {outputPath}");
        }
    }
}