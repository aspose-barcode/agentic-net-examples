// Title: Decode Base64‑Encoded HIBC QR LIC Barcode from Memory Stream
// Description: Demonstrates how to generate a HIBC QR LIC barcode, convert it to a Base64 string, and decode it back using a memory stream without writing any files to disk.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the ComplexBarcodeGenerator for creating HIBC QR LIC barcodes, the BarCodeReader for decoding, and memory‑stream handling for in‑memory image processing. Developers working with healthcare barcodes, QR‑based LIC symbology, or needing disk‑less barcode workflows will find this pattern useful.
// Prompt: Decode a base64‑encoded HIBC LIC barcode image string using a memory stream without writing to disk.
// Tags: hibc, qr, lic, barcode, generation, recognition, base64, memorystream, aspnet, aspnetcore, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates decoding a Base64‑encoded HIBC QR LIC barcode image using in‑memory streams.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates a HIBC QR LIC barcode, encodes it to Base64, then decodes and reads the barcode data.
    /// </summary>
    static void Main()
    {
        // Create primary data for a HIBC QR LIC barcode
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

        // Generate the barcode image in memory
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(primaryCodetext))
        {
            // Set image resolution (pixels per module)
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            using (MemoryStream imageStream = new MemoryStream())
            {
                // Save the barcode as PNG into the memory stream
                generator.Save(imageStream, BarCodeImageFormat.Png);

                // Convert the PNG bytes to a Base64 string
                string base64Image = Convert.ToBase64String(imageStream.ToArray());

                // Decode the Base64 string back to image bytes
                byte[] imageBytes = Convert.FromBase64String(base64Image);

                using (MemoryStream decodeStream = new MemoryStream(imageBytes))
                {
                    // Initialize the reader for HIBC QR LIC symbology
                    using (BarCodeReader reader = new BarCodeReader(decodeStream, DecodeType.HIBCQRLIC))
                    {
                        // Iterate through all detected barcodes (should be one)
                        foreach (BarCodeResult result in reader.ReadBarCodes())
                        {
                            Console.WriteLine("Decoded CodeText: " + result.CodeText);

                            // Attempt to parse the complex HIBC LIC codetext
                            HIBCLICComplexCodetext complex = ComplexCodetextReader.TryDecodeHIBCLIC(result.CodeText);

                            // Handle primary data
                            if (complex is HIBCLICPrimaryDataCodetext decodedPrimary)
                            {
                                Console.WriteLine("Product or Catalog Number: " + decodedPrimary.Data.ProductOrCatalogNumber);
                                Console.WriteLine("Labeler Identification Code: " + decodedPrimary.Data.LabelerIdentificationCode);
                                Console.WriteLine("Unit of Measure ID: " + decodedPrimary.Data.UnitOfMeasureID);
                            }
                            // Handle secondary and additional data
                            else if (complex is HIBCLICSecondaryAndAdditionalDataCodetext decodedSecondary)
                            {
                                Console.WriteLine("Lot Number: " + decodedSecondary.Data.LotNumber);
                                Console.WriteLine("Serial Number: " + decodedSecondary.Data.SerialNumber);
                                Console.WriteLine("Expiry Date: " + decodedSecondary.Data.ExpiryDate);
                            }
                            // Handle combined primary and secondary data
                            else if (complex is HIBCLICCombinedCodetext decodedCombined)
                            {
                                Console.WriteLine("Combined Primary Data - Product: " + decodedCombined.PrimaryData.ProductOrCatalogNumber);
                                Console.WriteLine("Combined Secondary Data - Lot: " + decodedCombined.SecondaryAndAdditionalData.LotNumber);
                            }
                        }
                    }
                }
            }
        }
    }
}