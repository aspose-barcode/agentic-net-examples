// Title: Decode combined HIBC LIC barcode from PNG and export JSON
// Description: Demonstrates reading a PNG containing a combined HIBC LIC barcode, decoding its complex payload, and saving the extracted fields as a formatted JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on HIBC QR/Lic symbology and complex codetext handling. It showcases the use of BarCodeReader with DecodeType.HIBCQRLIC, ComplexCodetextReader.TryDecodeHIBCLIC, and serialization of the resulting HIBCLICCombinedCodetext. Developers working with healthcare barcodes often need to extract product, lot, and expiration information from combined HIBC LIC codes, and this snippet provides a concise reference for that workflow.
// Prompt: Read a supplied combined HIBC LIC PNG, decode its payload with ComplexCodetextReader.TryDecodeHIBCLIC and save its data as JSON.
// Tags: hibc, lic, barcode, decoding, json, aspose.barcode, complexcodetextreader, barcodereader

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates decoding a combined HIBC LIC barcode from an image file and exporting the data to JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads the barcode image, decodes the complex HIBC LIC payload, and writes the extracted fields to a JSON file.
    /// </summary>
    static void Main()
    {
        // Path to the input PNG containing the combined HIBC LIC barcode.
        string inputPath = "combined_hibc_lic.png";

        // Verify that the input file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize the barcode reader for HIBC QR/Lic symbology.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.HIBCQRLIC))
        {
            // Iterate through all detected barcodes in the image.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Attempt to decode the complex HIBC LIC codetext.
                HIBCLICComplexCodetext complex = ComplexCodetextReader.TryDecodeHIBCLIC(result.CodeText);

                // Cast the decoded result to the combined codetext type.
                HIBCLICCombinedCodetext combined = complex as HIBCLICCombinedCodetext;
                if (combined == null)
                {
                    Console.WriteLine("Decoded barcode is not a combined HIBC LIC codetext.");
                    continue;
                }

                // Create an anonymous object containing the primary and secondary data fields.
                var dataObject = new
                {
                    PrimaryData = new
                    {
                        combined.PrimaryData.ProductOrCatalogNumber,
                        combined.PrimaryData.LabelerIdentificationCode,
                        combined.PrimaryData.UnitOfMeasureID
                    },
                    SecondaryData = new
                    {
                        combined.SecondaryAndAdditionalData.ExpiryDate,
                        combined.SecondaryAndAdditionalData.ExpiryDateFormat,
                        combined.SecondaryAndAdditionalData.Quantity,
                        combined.SecondaryAndAdditionalData.LotNumber,
                        combined.SecondaryAndAdditionalData.SerialNumber,
                        combined.SecondaryAndAdditionalData.DateOfManufacture
                    }
                };

                // Serialize the data object to a formatted JSON string.
                string json = JsonSerializer.Serialize(dataObject, new JsonSerializerOptions { WriteIndented = true });

                // Write the JSON output to a file.
                string outputPath = "hibc_lic_output.json";
                File.WriteAllText(outputPath, json);

                Console.WriteLine($"Decoded data saved to {outputPath}");
            }
        }
    }
}