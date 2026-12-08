// Title: Batch generate GS1 Code 128 barcodes from database records
// Description: Demonstrates generating GS1 Code 128 barcodes for each record in a collection and saving the images to a network share or local folder.
// Category-Description: This example belongs to the barcode generation category of Aspose.BarCode for .NET. It shows how to use the BarcodeGenerator class with EncodeTypes.GS1Code128 to create barcode images, configure parameters, and save them in PNG format. Developers often need to batch‑process data from databases or other sources to produce barcodes for labeling, inventory, or shipping.
// Prompt: Batch generate GS1 Code 128 barcodes from a database table, saving each image to a network share.
// Tags: gs1,code128,barcode,generation,batch,output,image,network share,aspose.barcode

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides a console application that batch‑generates GS1 Code 128 barcodes from sample records
/// and saves each image to a network share or a temporary local folder.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Iterates over sample barcode records, creates a barcode image
    /// for each using Aspose.BarCode, and writes the files to the target directory.
    /// </summary>
    static void Main()
    {
        // Simulated database records – replace with real DB access in production.
        var records = GetSampleRecords();

        // Destination folder (replace with actual network share UNC path if available).
        string networkSharePath = @"\\localhost\share\Barcodes";

        // Verify the network share exists; otherwise fall back to a temporary local folder.
        if (!Directory.Exists(networkSharePath))
        {
            networkSharePath = Path.Combine(Path.GetTempPath(), "Gs1Code128Barcodes");
        }

        // Ensure the output directory exists.
        Directory.CreateDirectory(networkSharePath);

        // Process each record and generate a barcode image.
        foreach (var record in records)
        {
            string fileName = $"Barcode_{record.Id}.png";
            string outputPath = Path.Combine(networkSharePath, fileName);

            try
            {
                // Create a generator for GS1 Code 128 with the record's code text.
                using (var generator = new BarcodeGenerator(EncodeTypes.GS1Code128, record.CodeText))
                {
                    // Optional: adjust X dimension for better readability.
                    generator.Parameters.Barcode.XDimension.Pixels = 2f;

                    // Prevent exceptions for invalid code text; generate best‑effort barcode.
                    generator.Parameters.Barcode.ThrowExceptionWhenCodeTextIncorrect = false;

                    // Save the barcode image as PNG.
                    generator.Save(outputPath, BarCodeImageFormat.Png);
                }

                Console.WriteLine($"Generated barcode for record {record.Id} at: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to generate barcode for record {record.Id}: {ex.Message}");
            }
        }

        Console.WriteLine("Batch generation completed.");
    }

    // Returns a small set of sample records representing rows from a database table.
    // In a real application, replace this with actual database access logic.
    private static List<BarcodeRecord> GetSampleRecords()
    {
        return new List<BarcodeRecord>
        {
            new BarcodeRecord { Id = 1, CodeText = "(01)12345678901231" },
            new BarcodeRecord { Id = 2, CodeText = "(01)00123456789012" },
            new BarcodeRecord { Id = 3, CodeText = "(01)00012345678901" },
            new BarcodeRecord { Id = 4, CodeText = "(01)12345678901234" },
            new BarcodeRecord { Id = 5, CodeText = "(01)98765432109876" }
        };
    }

    // Simple data model for a barcode record.
    private class BarcodeRecord
    {
        public int Id { get; set; }
        public string CodeText { get; set; }
    }
}