// Title: Read and Decode HIBC LIC Barcode Using ComplexCodetextReader
// Description: Demonstrates reading a HIBC LIC barcode from an image file stream and decoding its complex codetext into structured primary and secondary data.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on advanced decoding of HIBC LIC symbology. It showcases the BarCodeReader, DecodeType, and ComplexCodetextReader classes to extract detailed product, lot, and expiration information—common requirements in healthcare, logistics, and inventory management systems. Developers use these APIs to integrate barcode scanning and data extraction into .NET applications.
// Prompt: Read a HIBC LIC barcode from a file stream and decode it using ComplexCodetextReader.
// Tags: hibc, lic, barcode, decoding, complexcodetext, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that reads a HIBC LIC barcode from an image file and decodes its complex codetext.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional image path argument, reads the barcode, and prints decoded components.
    /// </summary>
    static void Main(string[] args)
    {
        // Determine the image path: use first argument if provided, otherwise default to "hibc_lic.png".
        string imagePath = args.Length > 0 ? args[0] : "hibc_lic.png";

        // Verify that the file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return;
        }

        // Open the image file as a read‑only stream.
        using (FileStream fileStream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
        {
            // Create a BarCodeReader configured for HIBC QR LIC decoding.
            using (BarCodeReader reader = new BarCodeReader(fileStream, DecodeType.HIBCQRLIC))
            {
                bool anyFound = false;

                // Iterate through all detected barcodes in the image.
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    anyFound = true;
                    Console.WriteLine($"Raw CodeText: {result.CodeText}");

                    // Attempt to decode the raw codetext into a complex HIBC LIC structure.
                    HIBCLICComplexCodetext complex = ComplexCodetextReader.TryDecodeHIBCLIC(result.CodeText);
                    if (complex == null)
                    {
                        Console.WriteLine("Unable to decode HIBC LIC codetext.");
                        continue;
                    }

                    // Handle the different possible complex codetext types.
                    if (complex is HIBCLICCombinedCodetext combined)
                    {
                        Console.WriteLine("Decoded as Combined Codetext:");
                        if (combined.PrimaryData != null)
                        {
                            Console.WriteLine($"  ProductOrCatalogNumber: {combined.PrimaryData.ProductOrCatalogNumber}");
                            Console.WriteLine($"  LabelerIdentificationCode: {combined.PrimaryData.LabelerIdentificationCode}");
                            Console.WriteLine($"  UnitOfMeasureID: {combined.PrimaryData.UnitOfMeasureID}");
                        }
                        if (combined.SecondaryAndAdditionalData != null)
                        {
                            var sec = combined.SecondaryAndAdditionalData;
                            Console.WriteLine($"  ExpiryDate: {sec.ExpiryDate}");
                            Console.WriteLine($"  Quantity: {sec.Quantity}");
                            Console.WriteLine($"  LotNumber: {sec.LotNumber}");
                            Console.WriteLine($"  SerialNumber: {sec.SerialNumber}");
                            Console.WriteLine($"  DateOfManufacture: {sec.DateOfManufacture}");
                        }
                    }
                    else if (complex is HIBCLICPrimaryDataCodetext primary)
                    {
                        Console.WriteLine("Decoded as Primary Data Codetext:");
                        if (primary.Data != null)
                        {
                            Console.WriteLine($"  ProductOrCatalogNumber: {primary.Data.ProductOrCatalogNumber}");
                            Console.WriteLine($"  LabelerIdentificationCode: {primary.Data.LabelerIdentificationCode}");
                            Console.WriteLine($"  UnitOfMeasureID: {primary.Data.UnitOfMeasureID}");
                        }
                    }
                    else if (complex is HIBCLICSecondaryAndAdditionalDataCodetext secondary)
                    {
                        Console.WriteLine("Decoded as Secondary and Additional Data Codetext:");
                        if (secondary.Data != null)
                        {
                            var sec = secondary.Data;
                            Console.WriteLine($"  ExpiryDate: {sec.ExpiryDate}");
                            Console.WriteLine($"  Quantity: {sec.Quantity}");
                            Console.WriteLine($"  LotNumber: {sec.LotNumber}");
                            Console.WriteLine($"  SerialNumber: {sec.SerialNumber}");
                            Console.WriteLine($"  DateOfManufacture: {sec.DateOfManufacture}");
                        }
                        Console.WriteLine($"  LinkCharacter: {secondary.LinkCharacter}");
                    }
                    else
                    {
                        Console.WriteLine("Decoded as unknown HIBC LIC codetext type.");
                    }
                }

                // Inform the user if no barcodes were detected.
                if (!anyFound)
                {
                    Console.WriteLine("No barcodes were detected in the image.");
                }
            }
        }
    }
}