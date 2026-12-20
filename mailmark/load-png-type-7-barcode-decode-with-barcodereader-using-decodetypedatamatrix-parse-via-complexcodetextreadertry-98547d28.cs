// Title: Decode Mailmark 2D Type_7 barcode and save result as JSON
// Description: Demonstrates loading a PNG image containing a Mailmark 2D Type_7 barcode, decoding it with BarCodeReader, extracting Mailmark fields via ComplexCodetextReader, and writing the data to a formatted JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition series, focusing on DataMatrix decoding and complex codetext parsing. It showcases the BarCodeReader class for image-based barcode extraction, the ComplexCodetextReader for interpreting Mailmark 2D structures, and System.Text.Json for output. Developers working with postal or logistics barcodes can use this pattern to integrate barcode data into their applications.
// Prompt: Load PNG Type_7 barcode, decode with BarCodeReader using DecodeType.DataMatrix, parse via ComplexCodetextReader.TryDecodeMailmark2D, and save JSON.
// Tags: datamatrix, mailmark, json, barcodereader, complexcodetextreader, aspose.barcode

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Program demonstrating decoding of a Mailmark 2D Type_7 barcode and exporting its data to JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the image, decodes the barcode, extracts Mailmark fields, and writes them to a JSON file.
    /// </summary>
    static void Main()
    {
        // Define input PNG file containing the Mailmark 2D Type_7 barcode and output JSON file path.
        string inputPath = "Mailmark2DType7.png";
        string outputPath = "mailmark2d.json";

        // Verify that the input file exists before attempting to read.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize BarCodeReader to scan for DataMatrix barcodes in the image.
        using (var reader = new BarCodeReader(inputPath, DecodeType.DataMatrix))
        {
            bool decoded = false;

            // Iterate through all detected barcodes.
            foreach (var result in reader.ReadBarCodes())
            {
                // Try to interpret the codetext as a Mailmark 2D structure.
                Mailmark2DCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmark == null)
                {
                    // Not a Mailmark 2D barcode; continue searching.
                    continue;
                }

                // Prepare an anonymous object with the relevant Mailmark fields.
                var data = new
                {
                    mailmark.UPUCountryID,
                    mailmark.InformationTypeID,
                    mailmark.VersionID,
                    mailmark.Class,
                    mailmark.SupplyChainID,
                    mailmark.ItemID,
                    mailmark.DestinationPostCodeAndDPS,
                    mailmark.RTSFlag,
                    mailmark.ReturnToSenderPostCode,
                    mailmark.CustomerContent
                };

                // Serialize the data to indented JSON.
                string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });

                // Write the JSON output to the specified file.
                File.WriteAllText(outputPath, json);
                Console.WriteLine($"Decoded data saved to {outputPath}");

                decoded = true;
                // Stop after the first successful Mailmark decode.
                break;
            }

            // Inform the user if no Mailmark 2D barcode was found.
            if (!decoded)
            {
                Console.WriteLine("No Mailmark 2D barcode could be decoded.");
            }
        }
    }
}