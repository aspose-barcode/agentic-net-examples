// Title: Load BMP Type C Mailmark barcode, decode and extract Format property
// Description: This example generates a Mailmark Type C barcode as a BMP image, reads it using BarCodeReader with DecodeType.Mailmark, parses the complex codetext, and writes the Format value to a text file.
// Category-Description: Demonstrates Aspose.BarCode complex barcode generation and recognition. It uses ComplexBarcodeGenerator to create Mailmark barcodes, MailmarkCodetext to define payload, BarCodeReader with DecodeType.Mailmark to read the image, and ComplexCodetextReader to parse the codetext. Typical scenarios include creating Mailmark labels for postal services and extracting their metadata programmatically. This example belongs to the “Complex Barcode (Mailmark) generation and decoding” collection, useful for developers working with postal barcode standards.
// Prompt: Load BMP Type C barcode, decode with BarCodeReader DecodeType.Mailmark, parse via ComplexCodetextReader.TryDecodeMailmark, extract Format property, and write to text file.
// Tags: mailmark, barcode, generation, recognition, complexbarcode, bmp, format, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating, reading, and parsing a Mailmark Type C barcode, then saving its Format value.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a BMP image of a Mailmark Type C barcode, decodes it, extracts the Format property, and writes it to a text file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "MailmarkDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the generated barcode image and the output text file
        string imagePath = Path.Combine(tempFolder, "MailmarkTypeC.bmp");
        string outputPath = Path.Combine(tempFolder, "Format.txt");

        // Set up Mailmark codetext for a Type C barcode
        var mailmark = new MailmarkCodetext
        {
            Format = 3, // Type C
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // Generate the barcode image using ComplexBarcodeGenerator
        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(imagePath, BarCodeImageFormat.Bmp);
        }

        // Verify that the image file was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create the barcode image.");
            return;
        }

        // Read and decode the Mailmark barcode from the BMP image
        using (var reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            var results = reader.ReadBarCodes();
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Extract the raw codetext from the first detected barcode
            var codeText = results[0].CodeText;

            // Parse the complex Mailmark codetext into a strongly‑typed object
            MailmarkCodetext decoded = ComplexCodetextReader.TryDecodeMailmark(codeText);
            if (decoded == null)
            {
                Console.WriteLine("Failed to parse Mailmark codetext.");
                return;
            }

            // Retrieve the Format property and write it to the output text file
            string formatValue = decoded.Format.ToString();
            File.WriteAllText(outputPath, formatValue);
            Console.WriteLine($"Format value ({formatValue}) written to: {outputPath}");
        }
    }
}