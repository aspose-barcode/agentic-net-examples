// Title: Generate and Decode HIBC QR LIC Barcodes in Batch
// Description: This example creates temporary HIBC QR LIC barcode images from sample product data, then decodes each image to retrieve and log the primary product or catalog number.
// Category-Description: Demonstrates Aspose.BarCode complex barcode generation and recognition for HIBC LIC (Labeler Identification Code) symbology. It uses ComplexBarcodeGenerator, HIBCLICPrimaryDataCodetext, and BarCodeReader with DecodeType.HIBCQRLIC to illustrate typical workflows such as batch barcode creation, file‑based decoding, and extracting primary data fields. Developers working with healthcare or logistics barcodes often need these APIs to automate label production and validation.
// Prompt: Iterate over a directory of barcode images, decode each HIBC LIC, and log primary product IDs.
// Tags: barcode, hibc, lic, generation, recognition, complexbarcode, aspnet, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates batch generation of HIBC QR LIC barcodes and subsequent decoding to extract product identifiers.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample HIBC QR LIC barcodes, saves them to a temporary folder, then reads each file and logs the primary product or catalog number.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for generated barcode images
        string tempDir = Path.Combine(Path.GetTempPath(), "HIBCLicBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Sample primary data for barcode generation (product, labeler, unit of measure)
        var sampleData = new List<(string product, string labeler, int uom)>
        {
            ("12345", "A999", 1),
            ("67890", "B888", 2),
            ("ABCDEF", "C777", 3)
        };

        var filePaths = new List<string>();
        int index = 1;

        // Generate HIBC LIC primary barcode images and store their file paths
        foreach (var data in sampleData)
        {
            string filePath = Path.Combine(tempDir, $"barcode{index}.png");

            var primaryCodetext = new HIBCLICPrimaryDataCodetext
            {
                BarcodeType = EncodeTypes.HIBCQRLIC,
                Data = new PrimaryData
                {
                    ProductOrCatalogNumber = data.product,
                    LabelerIdentificationCode = data.labeler,
                    UnitOfMeasureID = data.uom
                }
            };

            using (var generator = new ComplexBarcodeGenerator(primaryCodetext))
            {
                // Set barcode module size (pixel dimension) for better readability
                generator.Parameters.Barcode.XDimension.Pixels = 10;
                generator.Save(filePath);
            }

            filePaths.Add(filePath);
            index++;
        }

        // Decode each generated barcode and log the primary product or catalog number
        foreach (var path in filePaths)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine($"File not found: {path}");
                continue;
            }

            try
            {
                using (var reader = new BarCodeReader(path, DecodeType.HIBCQRLIC))
                {
                    foreach (var result in reader.ReadBarCodes())
                    {
                        // Attempt to parse the HIBC LIC codetext into a strongly‑typed object
                        var complex = ComplexCodetextReader.TryDecodeHIBCLIC(result.CodeText);
                        if (complex is HIBCLICPrimaryDataCodetext primary)
                        {
                            Console.WriteLine($"File: {Path.GetFileName(path)} - Product or catalog number: {primary.Data?.ProductOrCatalogNumber}");
                        }
                        else if (complex is HIBCLICCombinedCodetext combined)
                        {
                            Console.WriteLine($"File: {Path.GetFileName(path)} - Product or catalog number: {combined.PrimaryData?.ProductOrCatalogNumber}");
                        }
                        else
                        {
                            Console.WriteLine($"File: {Path.GetFileName(path)} - Unrecognized HIBC LIC format.");
                        }
                    }
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Failed to read {Path.GetFileName(path)}: {ex.Message}");
            }
        }
    }
}