// Title: Generate and Decode Mailmark Type L Barcode, Extract Format, Save to Text File
// Description: Demonstrates creating a Mailmark Type L barcode with XDimension 4 px, saving it as PNG, decoding it using BarCodeReader with DecodeType.Mailmark, parsing the codetext via ComplexCodetextReader, and writing the extracted Format value to a text file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode operations category. It shows how to use ComplexBarcodeGenerator, BarCodeReader, and ComplexCodetextReader to work with Mailmark barcodes—common tasks include generating, customizing dimensions, decoding, and extracting structured data. Developers needing to integrate Mailmark handling into .NET applications can follow this pattern.
// Prompt: Load PNG Type L barcode XDimension 4, decode via BarCodeReader DecodeType.Mailmark, parse with ComplexCodetextReader.TryDecodeMailmark, extract Format property, and write to text file.
// Tags: mailmark, barcode-generation, barcode-recognition, png, txt, complexbarcode, format-extraction

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that generates a Mailmark Type L barcode, decodes it,
/// extracts the Format field, and writes the value to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, decoding,
    /// parsing, and file output.
    /// </summary>
    static void Main()
    {
        // Prepare output directory and file paths
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDir);
        string imagePath = Path.Combine(outputDir, "mailmark.png");
        string textPath = Path.Combine(outputDir, "format.txt");

        // Create Mailmark codetext (Type L) with required fields
        MailmarkCodetext mailmark = new MailmarkCodetext
        {
            Format = 4,
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // Generate the barcode image with XDimension = 4 pixels and save as PNG
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Read and decode the Mailmark barcode from the generated image
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            BarCodeResult[] results = reader.ReadBarCodes();
            if (results.Length > 0)
            {
                // Obtain the raw codetext string from the first detected barcode
                string codeText = results[0].CodeText;

                // Parse the codetext into a strongly‑typed MailmarkCodetext object
                MailmarkCodetext decoded = ComplexCodetextReader.TryDecodeMailmark(codeText);
                if (decoded != null)
                {
                    // Extract the Format property and write it to a text file
                    string formatValue = decoded.Format.ToString();
                    File.WriteAllText(textPath, formatValue);

                    // Inform the user of the successful extraction
                    Console.WriteLine($"Extracted Format: {formatValue}");
                    Console.WriteLine($"Written to file: {textPath}");
                }
            }
        }
    }
}