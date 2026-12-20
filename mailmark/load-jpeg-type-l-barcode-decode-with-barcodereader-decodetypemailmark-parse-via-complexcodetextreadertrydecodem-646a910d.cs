// Title: Decode Mailmark Type L barcode and extract format
// Description: Demonstrates generating a Mailmark Type L barcode, decoding it with BarCodeReader, parsing the complex codetext, and writing the extracted Format value to a text file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode processing category. It shows how to use ComplexBarcodeGenerator to create a Mailmark barcode, BarCodeReader with DecodeType.Mailmark to read it, and ComplexCodetextReader to parse the codetext. Typical use cases include generating and validating Mailmark barcodes in logistics and extracting specific fields such as the format identifier. Developers working with Mailmark or other complex symbologies often need to generate, read, and dissect barcode data programmatically.
// Prompt: Load JPEG Type L barcode, decode with BarCodeReader DecodeType.Mailmark, parse via ComplexCodetextReader.TryDecodeMailmark, extract Format property, and write to text file.
// Tags: mailmark, barcode, generation, decoding, complexcodetext, format, jpeg, file-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating a Mailmark Type L barcode, decoding it, extracting the Format field, and saving it to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it, parses the codetext, and writes the Format value.
    /// </summary>
    static void Main()
    {
        // Prepare temporary file paths for the generated image and output text file
        string imagePath = Path.Combine(Path.GetTempPath(), "MailmarkTypeL.jpg");
        string outputPath = Path.Combine(Path.GetTempPath(), "MailmarkFormat.txt");

        // Create Mailmark 4-state (Type L) codetext with required properties
        MailmarkCodetext mailmark = new MailmarkCodetext
        {
            Format = 4,               // 4-state format
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // Generate the barcode image and save it as a JPEG file
        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(imagePath, BarCodeImageFormat.Jpeg);
        }

        // Read and decode the barcode from the generated image
        using (var reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            BarCodeResult[] results = reader.ReadBarCodes();

            // Ensure at least one barcode was detected
            if (results.Length > 0)
            {
                // Retrieve the raw codetext from the first result
                string codeText = results[0].CodeText;

                // Parse the complex Mailmark codetext into a strongly‑typed object
                MailmarkCodetext decoded = ComplexCodetextReader.TryDecodeMailmark(codeText);

                // If parsing succeeded, extract the Format value and write it to a text file
                if (decoded != null)
                {
                    string formatValue = decoded.Format.ToString();
                    File.WriteAllText(outputPath, formatValue);
                }
            }
        }
    }
}