// Title: Read and Decode Primary HIBC LIC Barcode from PNG
// Description: Demonstrates how to generate a primary HIBC LIC barcode image, read it using BarCodeReader with DecodeType.HIBCQRLIC, and save the extracted data to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of ComplexBarcodeGenerator for creating HIBC LIC barcodes and BarCodeReader for decoding them. Typical scenarios include healthcare product labeling, inventory tracking, and regulatory compliance where HIBC (Health Industry Bar Code) data must be encoded, scanned, and persisted. Developers often need to work with classes like ComplexBarcodeGenerator, BarCodeReader, DecodeType, and ComplexCodetextReader to handle complex barcode symbologies.
// Prompt: Read primary HIBC LIC PNG image using BarCodeReader with DecodeType.HIBCQRLIC and save decoded text to file.
// Tags: hibc, lic, barcode, generation, recognition, decode, png, file, aspose.barcode, complexbarcode, primarydata, textfile

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a primary HIBC LIC barcode image,
/// reads it back, extracts the embedded data, and writes the data to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates a barcode if missing, decodes it, and saves the result.
    /// </summary>
    static void Main()
    {
        // Paths for the barcode image and the output text file
        string imagePath = "HIBCLICPrimary.png";
        string outputPath = "decoded.txt";

        // ------------------------------------------------------------
        // Ensure a sample barcode image exists; create it if absent
        // ------------------------------------------------------------
        if (!File.Exists(imagePath))
        {
            // Prepare primary HIBC LIC data to encode
            HIBCLICPrimaryDataCodetext primaryCodetext = new HIBCLICPrimaryDataCodetext
            {
                BarcodeType = EncodeTypes.HIBCQRLIC,
                Data = new PrimaryData
                {
                    ProductOrCatalogNumber = "12345",
                    LabelerIdentificationCode = "A999",
                    UnitOfMeasureID = 1
                }
            };

            // Generate the barcode image using ComplexBarcodeGenerator
            using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(primaryCodetext))
            {
                // Set the X-dimension (module size) in pixels for better readability
                generator.Parameters.Barcode.XDimension.Pixels = 10;
                generator.Save(imagePath);
            }
        }

        // ------------------------------------------------------------
        // Read and decode the HIBC LIC barcode from the image file
        // ------------------------------------------------------------
        if (File.Exists(imagePath))
        {
            // Initialize the reader for HIBC QR LIC symbology
            using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.HIBCQRLIC))
            {
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Skip results without text
                    if (string.IsNullOrEmpty(result.CodeText))
                        continue;

                    // Attempt to parse the complex HIBC LIC codetext
                    HIBCLICComplexCodetext complex = ComplexCodetextReader.TryDecodeHIBCLIC(result.CodeText);
                    HIBCLICPrimaryDataCodetext primary = complex as HIBCLICPrimaryDataCodetext;

                    // If primary data is present, format and write it to the output file
                    if (primary != null && primary.Data != null)
                    {
                        string decodedText =
                            $"ProductOrCatalogNumber: {primary.Data.ProductOrCatalogNumber}{Environment.NewLine}" +
                            $"LabelerIdentificationCode: {primary.Data.LabelerIdentificationCode}{Environment.NewLine}" +
                            $"UnitOfMeasureID: {primary.Data.UnitOfMeasureID}{Environment.NewLine}";

                        File.WriteAllText(outputPath, decodedText);
                        Console.WriteLine("Decoded data saved to " + outputPath);
                        return;
                    }
                }

                // No valid primary HIBC LIC data found in the scanned image
                Console.WriteLine("No valid HIBC LIC primary data found in the image.");
            }
        }
        else
        {
            // Image file could not be located
            Console.WriteLine("Image file not found: " + imagePath);
        }
    }
}