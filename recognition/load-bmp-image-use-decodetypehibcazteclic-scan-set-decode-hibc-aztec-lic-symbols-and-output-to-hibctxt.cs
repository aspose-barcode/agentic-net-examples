// Title: Decode HIBC Aztec LIC barcode from BMP image
// Description: Demonstrates loading a BMP image, scanning for HIBC Aztec LIC barcodes using Aspose.BarCode, and writing decoded data to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on complex HIBC Aztec LIC symbology. It showcases the use of BarCodeReader with a specific BaseDecodeType, ComplexCodetextReader for parsing HIBC LIC data, and standard .NET I/O for output. Developers working with medical or pharmaceutical labeling often need to extract product, lot, and expiry information from HIBC Aztec LIC barcodes, making this pattern a common requirement.
// Prompt: Load a BMP image, use DecodeType.HIBCAztecLIC scan set, decode HIBC Aztec LIC symbols, and output to hibc.txt.
// Tags: hibc, aztec, lic, barcode, decoding, aspose.barcode, bmp, textfile

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that reads HIBC Aztec LIC barcodes from a BMP image
/// and writes the extracted information to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Loads the image, decodes HIBC Aztec LIC symbols, and outputs results.
    /// </summary>
    static void Main()
    {
        // Paths for input image and output text file
        string imagePath = "input.bmp";
        string outputPath = "hibc.txt";

        // Verify that the input image exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Set the decode type to HIBCAztecLIC to target the specific symbology
        BaseDecodeType decodeType = DecodeType.HIBCAztecLIC;

        // Initialize the barcode reader with the image and decode type
        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            // Read all barcodes found in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // Open a StreamWriter to create/overwrite the output file
            using (var writer = new StreamWriter(outputPath, false))
            {
                // Process each barcode result
                foreach (BarCodeResult result in results)
                {
                    // Write the raw code text
                    writer.WriteLine($"CodeText: {result.CodeText}");

                    // Attempt to parse the HIBC LIC complex code text
                    var complex = ComplexCodetextReader.TryDecodeHIBCLIC(result.CodeText);

                    // Handle combined primary and secondary data
                    if (complex is HIBCLICCombinedCodetext combined)
                    {
                        // Write primary data fields if present
                        if (combined.PrimaryData != null)
                        {
                            writer.WriteLine($"ProductOrCatalogNumber: {combined.PrimaryData.ProductOrCatalogNumber}");
                            writer.WriteLine($"LabelerIdentificationCode: {combined.PrimaryData.LabelerIdentificationCode}");
                            writer.WriteLine($"UnitOfMeasureID: {combined.PrimaryData.UnitOfMeasureID}");
                        }

                        // Write secondary and additional data fields if present
                        if (combined.SecondaryAndAdditionalData != null)
                        {
                            var sec = combined.SecondaryAndAdditionalData;
                            writer.WriteLine($"ExpiryDate: {sec.ExpiryDate}");
                            writer.WriteLine($"Quantity: {sec.Quantity}");
                            writer.WriteLine($"LotNumber: {sec.LotNumber}");
                            writer.WriteLine($"SerialNumber: {sec.SerialNumber}");
                            writer.WriteLine($"DateOfManufacture: {sec.DateOfManufacture}");
                        }
                    }
                    // Handle primary data only
                    else if (complex is HIBCLICPrimaryDataCodetext primary)
                    {
                        if (primary.Data != null)
                        {
                            writer.WriteLine($"ProductOrCatalogNumber: {primary.Data.ProductOrCatalogNumber}");
                            writer.WriteLine($"LabelerIdentificationCode: {primary.Data.LabelerIdentificationCode}");
                            writer.WriteLine($"UnitOfMeasureID: {primary.Data.UnitOfMeasureID}");
                        }
                    }
                    // Handle secondary and additional data only
                    else if (complex is HIBCLICSecondaryAndAdditionalDataCodetext secondary)
                    {
                        if (secondary.Data != null)
                        {
                            var sec = secondary.Data;
                            writer.WriteLine($"ExpiryDate: {sec.ExpiryDate}");
                            writer.WriteLine($"Quantity: {sec.Quantity}");
                            writer.WriteLine($"LotNumber: {sec.LotNumber}");
                            writer.WriteLine($"SerialNumber: {sec.SerialNumber}");
                            writer.WriteLine($"DateOfManufacture: {sec.DateOfManufacture}");
                        }
                    }

                    // Separator between barcode entries
                    writer.WriteLine("---");
                }
            }
        }

        // Inform the user that processing is complete
        Console.WriteLine($"Decoding completed. Results written to {outputPath}");
    }
}