// Title: Load BMP Type L Mailmark barcode, decode and extract Format
// Description: Demonstrates generating a Mailmark Type L barcode, reading it with BarCodeReader using DecodeType.Mailmark, parsing the codetext, and writing the Format value to a text file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation and recognition category. It showcases the use of ComplexBarcodeGenerator to create Mailmark barcodes, BarCodeReader with DecodeType.Mailmark for detection, and ComplexCodetextReader for parsing. Developers working with logistics, postal services, or any scenario requiring Mailmark processing can use these APIs to generate, read, and extract detailed Mailmark information.
// Prompt: Load BMP Type L barcode, decode with BarCodeReader DecodeType.Mailmark, parse via ComplexCodetextReader.TryDecodeMailmark, extract Format property, and write to text file.
// Tags: mailmark, barcode, generation, recognition, complexbarcode, bmp, format, file-output, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating, reading, and extracting the Format from a Mailmark Type L barcode saved as BMP.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Mailmark Type L barcode if missing, reads it, parses the codetext, and writes the Format value to a text file.
    /// </summary>
    static void Main()
    {
        // Define temporary file paths for the barcode image and output text file
        string imagePath = Path.Combine(Path.GetTempPath(), "MailmarkTypeL.bmp");
        string outputPath = Path.Combine(Path.GetTempPath(), "MailmarkFormat.txt");

        // Generate a Mailmark Type L barcode if it does not already exist
        if (!File.Exists(imagePath))
        {
            // Create Mailmark codetext with required properties
            MailmarkCodetext mailmarkCode = new MailmarkCodetext
            {
                Format = 4,                     // Type L format identifier
                VersionID = 1,
                Class = "0",
                SupplychainID = 384224,
                ItemID = 16563762,
                DestinationPostCodePlusDPS = "EF61AH8T "
            };

            // Initialize generator with the Mailmark codetext
            ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmarkCode);
            // Set barcode image resolution (pixel size of a module)
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            // Save the generated barcode as a BMP file
            generator.Save(imagePath, BarCodeImageFormat.Bmp);
        }

        // Ensure the barcode image file exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Read and decode the Mailmark barcode from the BMP image
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            BarCodeResult[] results = reader.ReadBarCodes();

            // Verify that at least one barcode was detected
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Parse the codetext of the first detected barcode into a MailmarkCodetext object
            MailmarkCodetext decoded = ComplexCodetextReader.TryDecodeMailmark(results[0].CodeText);
            if (decoded == null)
            {
                Console.WriteLine("Failed to parse Mailmark codetext.");
                return;
            }

            // Extract the Format property and write it to the output text file
            string formatText = decoded.Format.ToString();
            File.WriteAllText(outputPath, formatText);
            Console.WriteLine($"Mailmark Format ({decoded.Format}) written to: {outputPath}");
        }
    }
}