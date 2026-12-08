// Title: Batch generation of HIBC Code 39 LIC barcodes saved to a zip file
// Description: This example creates ten HIBC Code 39 LIC barcodes with sequential primary product numbers and writes each PNG image into a single zip archive.
// Category-Description: Demonstrates Aspose.BarCode complex barcode generation for the HIBC Code 39 LIC symbology. It uses the ComplexBarcodeGenerator and HIBCLICPrimaryDataCodetext classes to build healthcare‑related barcodes, a common requirement for labeling medical devices, pharmaceuticals, and inventory. Developers often need to produce multiple barcodes programmatically and package them for distribution, which this sample illustrates.
// Prompt: Batch generate ten Code 39 HIBC LIC barcodes with varying primary product numbers and store them in a zip archive.
// Tags: barcode, code39, hibc, lic, batch, zip, aspose.barcode, complexbarcode, png

using System;
using System.IO;
using System.IO.Compression;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates how to generate a batch of HIBC Code 39 LIC barcodes and store them in a zip archive.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates ten barcodes, saves each as PNG, and packages them into a zip file.
    /// </summary>
    static void Main()
    {
        // Define the output zip file path in the current working directory.
        string zipPath = Path.Combine(Directory.GetCurrentDirectory(), "HIBC_Code39_LIC_Batch.zip");

        // Create the zip archive and open a file stream for writing.
        using (FileStream zipFileStream = new FileStream(zipPath, FileMode.Create))
        using (ZipArchive zipArchive = new ZipArchive(zipFileStream, ZipArchiveMode.Create))
        {
            // Generate ten barcodes with sequential product numbers.
            for (int i = 1; i <= 10; i++)
            {
                // Build primary data for the HIBC Code 39 LIC barcode.
                HIBCLICPrimaryDataCodetext codetext = new HIBCLICPrimaryDataCodetext
                {
                    BarcodeType = EncodeTypes.HIBCCode39LIC,
                    Data = new PrimaryData
                    {
                        ProductOrCatalogNumber = $"P{i:0000}",
                        LabelerIdentificationCode = "A999",
                        UnitOfMeasureID = 1
                    }
                };

                // Use ComplexBarcodeGenerator to create the barcode image.
                using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(codetext))
                {
                    // Set the X-dimension (module width) for better readability.
                    generator.Parameters.Barcode.XDimension.Pixels = 5f;

                    // Save the generated image to a memory stream in PNG format.
                    using (MemoryStream imageStream = new MemoryStream())
                    {
                        generator.Save(imageStream, BarCodeImageFormat.Png);
                        imageStream.Position = 0; // Reset stream position for reading.

                        // Create a new entry in the zip archive for this barcode image.
                        ZipArchiveEntry entry = zipArchive.CreateEntry($"barcode_{i}.png");
                        using (Stream entryStream = entry.Open())
                        {
                            // Copy the PNG data into the zip entry.
                            imageStream.CopyTo(entryStream);
                        }
                    }
                }
            }
        }

        // Inform the user where the zip file has been saved.
        Console.WriteLine($"Batch of 10 HIBC Code 39 LIC barcodes saved to: {zipPath}");
    }
}