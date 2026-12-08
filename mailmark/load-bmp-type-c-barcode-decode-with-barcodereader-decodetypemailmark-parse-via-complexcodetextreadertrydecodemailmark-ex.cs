// Title: Load BMP Mailmark Type C barcode, decode and extract Format property
// Description: Demonstrates loading a BMP image containing a Mailmark Type C barcode, decoding it with BarCodeReader, parsing the complex codetext, and writing the Format value to a text file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode operations collection. It showcases the use of ComplexBarcodeGenerator to create a Mailmark barcode, BarCodeReader with DecodeType.Mailmark to read it, and ComplexCodetextReader to parse the codetext. Developers working with Mailmark or other complex symbologies often need to generate sample images, decode them, and extract specific data fields for downstream processing.
// Prompt: Load BMP Type C barcode, decode with BarCodeReader DecodeType.Mailmark, parse via ComplexCodetextReader.TryDecodeMailmark, extract Format property, and write to text file.
// Tags: mailmark, barcode, decode, complexbarcode, aspose.barcode, bmp, format extraction, text file

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that generates (if needed) a Mailmark Type C barcode image,
/// reads it, decodes the complex codetext and writes the Format value to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example.
    /// </summary>
    static void Main()
    {
        // Paths for the input barcode image and the output text file
        string imagePath = "Mailmark4State.bmp";
        string outputPath = "format.txt";

        // ------------------------------------------------------------
        // Ensure the barcode image exists; generate a sample if missing
        // ------------------------------------------------------------
        if (!File.Exists(imagePath))
        {
            // Create a Mailmark 4‑state codetext instance with sample data
            MailmarkCodetext mailmarkCode = new MailmarkCodetext
            {
                Format = 4,
                VersionID = 1,
                Class = "0",
                SupplychainID = 384224,
                ItemID = 16563762,
                DestinationPostCodePlusDPS = "EF61AH8T "
            };

            // Generate the barcode image and save it as BMP
            using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmarkCode))
            {
                generator.Save(imagePath, BarCodeImageFormat.Bmp);
            }
        }

        // ------------------------------------------------------------
        // Read and decode the Mailmark barcode from the BMP image
        // ------------------------------------------------------------
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            BarCodeResult[] results = reader.ReadBarCodes();

            if (results.Length > 0)
            {
                // Parse the complex codetext to obtain a strongly‑typed Mailmark object
                MailmarkCodetext decoded = ComplexCodetextReader.TryDecodeMailmark(results[0].CodeText);

                if (decoded != null)
                {
                    // Extract the Format property and write it to the output file
                    string formatValue = decoded.Format.ToString();
                    File.WriteAllText(outputPath, formatValue);
                    Console.WriteLine($"Format extracted: {formatValue}");
                }
                else
                {
                    Console.WriteLine("Failed to decode Mailmark codetext.");
                }
            }
            else
            {
                Console.WriteLine("No Mailmark barcode detected in the image.");
            }
        }
    }
}