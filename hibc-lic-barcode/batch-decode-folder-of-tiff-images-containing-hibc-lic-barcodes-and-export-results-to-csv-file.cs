// Title: Batch decode HIBC QR‑LIC barcodes from TIFF images and export to CSV
// Description: Demonstrates how to generate sample HIBC QR‑LIC barcode images, read them from a folder, decode each barcode, and write the extracted data to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of ComplexBarcodeGenerator for creating HIBC QR‑LIC barcodes, BarCodeReader for decoding, and the ComplexCodetextReader for parsing HIBC codetext. Developers working with healthcare barcodes often need to batch‑process image files, extract product information, and store results in a structured format such as CSV.
// Prompt: Batch decode a folder of TIFF images containing HIBC LIC barcodes and export results to a CSV file.
// Tags: barcode,hibc,qr-lic,decode,recognition,csv,complexbarcode,aspose.barcode

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates batch generation, decoding, and CSV export of HIBC QR‑LIC barcodes stored as TIFF images.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates sample images, decodes them, and writes results to a CSV file.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Create a dedicated temporary folder for generated images and results
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // --------------------------------------------------------------
        // Generate sample HIBC QR‑LIC barcode images and collect file paths
        // --------------------------------------------------------------
        List<string> imageFiles = new List<string>();
        for (int i = 1; i <= 5; i++)
        {
            string filePath = Path.Combine(tempFolder, $"HIBCLIC_{i}.tif");

            HIBCLICPrimaryDataCodetext codetext = new HIBCLICPrimaryDataCodetext
            {
                BarcodeType = EncodeTypes.HIBCQRLIC,
                Data = new PrimaryData
                {
                    ProductOrCatalogNumber = $"P{i:D4}",
                    LabelerIdentificationCode = $"L{i:D3}",
                    UnitOfMeasureID = i
                }
            };

            using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(codetext))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 10f;
                generator.Save(filePath, BarCodeImageFormat.Tiff);
            }

            imageFiles.Add(filePath);
        }

        // -----------------------------------------
        // Prepare CSV output with header row
        // -----------------------------------------
        string csvPath = Path.Combine(tempFolder, "Results.csv");
        StringBuilder csvBuilder = new StringBuilder();
        csvBuilder.AppendLine("FileName,ProductOrCatalogNumber,LabelerIdentificationCode,UnitOfMeasureID,CodeText");

        // -------------------------------------------------
        // Decode each TIFF image and append results to CSV
        // -------------------------------------------------
        foreach (string imageFile in imageFiles)
        {
            if (!File.Exists(imageFile))
            {
                Console.WriteLine($"File not found: {imageFile}");
                continue;
            }

            try
            {
                using (BarCodeReader reader = new BarCodeReader(imageFile, DecodeType.HIBCQRLIC))
                {
                    BarCodeResult[] results = reader.ReadBarCodes();
                    if (results.Length == 0)
                    {
                        Console.WriteLine($"No barcode detected in {Path.GetFileName(imageFile)}");
                        continue;
                    }

                    foreach (BarCodeResult result in results)
                    {
                        HIBCLICComplexCodetext complex = ComplexCodetextReader.TryDecodeHIBCLIC(result.CodeText);
                        if (complex is HIBCLICPrimaryDataCodetext primary)
                        {
                            string line = $"{Path.GetFileName(imageFile)},{primary.Data.ProductOrCatalogNumber},{primary.Data.LabelerIdentificationCode},{primary.Data.UnitOfMeasureID},\"{result.CodeText}\"";
                            csvBuilder.AppendLine(line);
                        }
                        else
                        {
                            Console.WriteLine($"Unsupported HIBC codetext in {Path.GetFileName(imageFile)}");
                        }
                    }
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error loading image {Path.GetFileName(imageFile)}: {ex.Message}");
            }
        }

        // -------------------------------
        // Write accumulated data to CSV
        // -------------------------------
        File.WriteAllText(csvPath, csvBuilder.ToString());
        Console.WriteLine($"Decoding completed. CSV saved to: {csvPath}");
    }
}