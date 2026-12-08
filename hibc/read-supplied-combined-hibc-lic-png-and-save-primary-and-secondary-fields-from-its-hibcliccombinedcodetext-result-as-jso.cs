// Title: Read combined HIBC LIC barcode from PNG and export fields to JSON
// Description: Demonstrates how to decode a combined HIBC QR/Licensed Identification Code (LIC) barcode from an image file and serialize its primary and secondary data fields to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on complex barcode types such as HIBCLIC. It shows how to use BarCodeReader with DecodeType.HIBCQRLIC, ComplexCodetextReader, and the HIBCLICCombinedCodetext class to extract structured data. Developers working with healthcare or logistics barcodes often need to parse primary product information and secondary attributes like expiry dates, lot numbers, and quantities, and then persist them in common formats like JSON.
// Prompt: Read a supplied combined HIBC LIC PNG and save the primary and secondary fields from its HIBCLICCombinedCodetext result as JSON.
// Tags: barcode, hibc, lic, combined, json, aspose.barcode, barcode-recognition, complex-barcode

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that reads a combined HIBC LIC barcode from an image,
/// extracts its primary and secondary data, and writes the information to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path to the source PNG image containing the combined HIBC LIC barcode.
        string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "combined_hibc_lic.png");

        // Verify that the image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Define the output path for the generated JSON file.
        string jsonOutputPath = Path.Combine(Directory.GetCurrentDirectory(), "hibc_lic_data.json");

        try
        {
            // Initialize the barcode reader for the specific HIBC QR/Licensed Identification Code type.
            using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.HIBCQRLIC))
            {
                // Read all barcodes found in the image.
                var results = reader.ReadBarCodes();

                // Iterate through each detected barcode result.
                foreach (var result in results)
                {
                    // Attempt to decode the complex HIBCLIC codetext.
                    HIBCLICComplexCodetext complex = ComplexCodetextReader.TryDecodeHIBCLIC(result.CodeText);

                    // Check if the decoded result is a combined codetext (contains primary and secondary data).
                    if (complex is HIBCLICCombinedCodetext combined)
                    {
                        // Create an anonymous object that mirrors the desired JSON structure.
                        var data = new
                        {
                            PrimaryData = new
                            {
                                ProductOrCatalogNumber = combined.PrimaryData?.ProductOrCatalogNumber,
                                LabelerIdentificationCode = combined.PrimaryData?.LabelerIdentificationCode,
                                UnitOfMeasureID = combined.PrimaryData?.UnitOfMeasureID
                            },
                            SecondaryAndAdditionalData = new
                            {
                                ExpiryDate = combined.SecondaryAndAdditionalData?.ExpiryDate,
                                ExpiryDateFormat = combined.SecondaryAndAdditionalData?.ExpiryDateFormat.ToString(),
                                Quantity = combined.SecondaryAndAdditionalData?.Quantity,
                                LotNumber = combined.SecondaryAndAdditionalData?.LotNumber,
                                SerialNumber = combined.SecondaryAndAdditionalData?.SerialNumber,
                                DateOfManufacture = combined.SecondaryAndAdditionalData?.DateOfManufacture
                            }
                        };

                        // Serialize the data object to a formatted JSON string.
                        string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });

                        // Write the JSON string to the output file.
                        File.WriteAllText(jsonOutputPath, json);
                        Console.WriteLine($"JSON data written to: {jsonOutputPath}");
                        return; // Exit after successfully processing the first combined codetext.
                    }
                }

                // If no combined HIBC LIC codetext was found, inform the user.
                Console.WriteLine("No combined HIBC LIC codetext found in the image.");
            }
        }
        catch (Exception ex)
        {
            // Output any unexpected errors that occur during processing.
            Console.WriteLine($"Error processing barcode: {ex.Message}");
        }
    }
}