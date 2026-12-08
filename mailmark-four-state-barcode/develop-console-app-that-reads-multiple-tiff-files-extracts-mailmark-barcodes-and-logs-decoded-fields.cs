// Title: Mailmark Barcode Extraction from Multiple TIFF Files
// Description: Demonstrates how to generate Mailmark 4‑state barcodes, save them as TIFF images, read the images, decode the Mailmark data, and log the extracted fields.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of ComplexBarcodeGenerator for creating Mailmark barcodes and BarCodeReader with DecodeType.Mailmark for extracting them. Typical use cases include batch processing of shipping labels, postal automation, and bulk verification of Mailmark data where developers need to generate, read, and interpret Mailmark symbology in image files.
// Prompt: Develop a console app that reads multiple TIFF files, extracts Mailmark barcodes, and logs decoded fields.
// Tags: mailmark, barcode, generation, recognition, tiff, console, aspnet.barcode, complexbarcode, decode

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Sample console application that generates Mailmark barcodes, saves them as TIFF files,
/// reads the files back, decodes the Mailmark information, and writes the extracted fields to the console.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample files
        string folder = Path.Combine(Path.GetTempPath(), "MailmarkBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);

        // Generate sample Mailmark 4‑state barcodes and save them as TIFF files
        var generatedFiles = new List<string>();
        for (int i = 0; i < 3; i++)
        {
            // Configure Mailmark codetext properties
            var mailmark = new MailmarkCodetext
            {
                Format = 4,
                VersionID = 1,
                Class = "0",
                SupplychainID = 384224,
                ItemID = 16563762 + i,
                DestinationPostCodePlusDPS = "EF61AH8T "
            };

            // Generate the barcode image and save it as a TIFF file
            using (var generator = new ComplexBarcodeGenerator(mailmark))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                string filePath = Path.Combine(folder, $"Mailmark_{i}.tif");
                generator.Save(filePath, BarCodeImageFormat.Tiff);
                generatedFiles.Add(filePath);
            }
        }

        // Read each generated TIFF file, extract Mailmark barcodes, and log decoded fields
        foreach (string filePath in generatedFiles)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                continue;
            }

            // Initialize the barcode reader for Mailmark symbology
            using (var reader = new BarCodeReader(filePath, DecodeType.Mailmark))
            {
                // Iterate through all detected barcodes in the image
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Attempt to decode the Mailmark codetext into its component fields
                    MailmarkCodetext decoded = ComplexCodetextReader.TryDecodeMailmark(result.CodeText);
                    if (decoded == null)
                    {
                        Console.WriteLine($"Failed to decode Mailmark codetext in file {Path.GetFileName(filePath)}.");
                        continue;
                    }

                    // Output the decoded Mailmark fields to the console
                    Console.WriteLine($"File: {Path.GetFileName(filePath)}");
                    Console.WriteLine($"Format: {decoded.Format}");
                    Console.WriteLine($"VersionID: {decoded.VersionID}");
                    Console.WriteLine($"Class: {decoded.Class}");
                    Console.WriteLine($"SupplychainID: {decoded.SupplychainID}");
                    Console.WriteLine($"ItemID: {decoded.ItemID}");
                    Console.WriteLine($"DestinationPostCodePlusDPS: {decoded.DestinationPostCodePlusDPS}");
                    Console.WriteLine();
                }
            }
        }
    }
}