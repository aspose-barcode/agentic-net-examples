// Title: Decode MaxiCode (Mode 2/3) PNG and Export Carrier Fields to CSV
// Description: Demonstrates how to read a MaxiCode PNG (Mode 2 or Mode 3), decode its carrier fields using ComplexCodetextReader, and write the extracted data to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode barcode decoding category, focusing on complex barcode types such as MaxiCode. It showcases the use of BarCodeReader, DecodeType.MaxiCode, and ComplexCodetextReader.TryDecodeMaxiCode to extract structured information. Developers working with shipping or logistics solutions often need to parse MaxiCode data and export it for further processing, making this pattern a common requirement.
// Prompt: Read a supplied MaxiCode Mode2 or Mode3 PNG, decode it with ComplexCodetextReader.TryDecodeMaxiCode and save the carrier fields to CSV.
// Tags: maxicode, barcode decoding, csv export, aspose.barcode, complexcodetextreader, shipping, logistics

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Provides a console application that decodes MaxiCode (Mode 2/3) images and exports carrier fields to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads the input PNG, extracts postal code, country code, service category and second message, and writes them to a CSV.
    /// </summary>
    static void Main()
    {
        // Define input image and output CSV paths
        string inputPath = "MaxiCode.png";
        string outputCsv = "MaxiCodeData.csv";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Prepare CSV records with header row
        var records = new List<string>();
        records.Add("PostalCode,CountryCode,ServiceCategory,SecondMessage");

        // Initialize the barcode reader for MaxiCode
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.MaxiCode))
        {
            // Iterate through all detected barcodes (should be one for this example)
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Determine the MaxiCode mode (2 or 3) from the extended result
                var mode = result.Extended.MaxiCode.Mode;

                // Attempt to decode the complex MaxiCode payload
                MaxiCodeCodetext complex = ComplexCodetextReader.TryDecodeMaxiCode(mode, result.CodeText);
                if (complex == null)
                    continue; // Skip if decoding failed

                // Variables to hold extracted fields
                string postalCode = "";
                int countryCode = 0;
                int serviceCategory = 0;
                string secondMessage = "";

                // Handle Mode 2 payload
                if (complex is MaxiCodeCodetextMode2 mode2)
                {
                    postalCode = mode2.PostalCode;
                    countryCode = mode2.CountryCode;
                    serviceCategory = mode2.ServiceCategory;
                    secondMessage = ExtractSecondMessage(mode2.SecondMessage);
                }
                // Handle Mode 3 payload
                else if (complex is MaxiCodeCodetextMode3 mode3)
                {
                    postalCode = mode3.PostalCode;
                    countryCode = mode3.CountryCode;
                    serviceCategory = mode3.ServiceCategory;
                    secondMessage = ExtractSecondMessage(mode3.SecondMessage);
                }
                else
                {
                    continue; // Unsupported mode; skip
                }

                // Build CSV line with proper escaping
                string line = $"{EscapeCsv(postalCode)},{countryCode},{serviceCategory},{EscapeCsv(secondMessage)}";
                records.Add(line);
            }
        }

        // Write all records to the CSV file
        using (var writer = new StreamWriter(outputCsv, false))
        {
            foreach (var line in records)
            {
                writer.WriteLine(line);
            }
        }

        Console.WriteLine($"Decoding completed. CSV saved to {outputCsv}");
    }

    /// <summary>
    /// Extracts a readable string from the second message object, handling both standard and structured formats.
    /// </summary>
    /// <param name="second">The second message object from the MaxiCode payload.</param>
    /// <returns>A plain text representation of the second message.</returns>
    static string ExtractSecondMessage(object second)
    {
        if (second is MaxiCodeStandardSecondMessage std)
        {
            return std.Message ?? "";
        }
        else if (second is MaxiCodeStructuredSecondMessage structured)
        {
            if (structured.Identifiers != null)
                return string.Join(" ", structured.Identifiers);
        }
        return "";
    }

    /// <summary>
    /// Escapes a CSV field according to RFC 4180 rules.
    /// </summary>
    /// <param name="field">The field value to escape.</param>
    /// <returns>The escaped field ready for CSV output.</returns>
    static string EscapeCsv(string field)
    {
        if (field == null)
            return "";
        if (field.Contains(",") || field.Contains("\"") || field.Contains("\n"))
        {
            string escaped = field.Replace("\"", "\"\"");
            return $"\"{escaped}\"";
        }
        return field;
    }
}