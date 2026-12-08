// Title: Batch generate and read Mailmark barcodes, export results to CSV
// Description: Demonstrates generating multiple Mailmark 4‑state barcode images, reading them back, and writing decoded data to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows how to use ComplexBarcodeGenerator to create Mailmark barcodes, BarCodeReader with DecodeType.Mailmark to decode them, and how to export the extracted fields to CSV. Developers working with bulk barcode processing, mail logistics, or data extraction can use these APIs for automated workflows.
// Prompt: Batch read multiple Mailmark barcode images from a directory and output their decoded data to CSV.
// Tags: mailmark, barcode, batch, csv, generation, recognition, complexbarcode, aspose.barcode

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates batch creation of Mailmark barcodes, their recognition, and CSV export of decoded data.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample Mailmark images, reads them, and writes decoded information to a CSV file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the batch operation
        string batchFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(batchFolder);

        // Generate sample Mailmark 4‑state barcode images and collect their file paths
        List<string> imageFiles = new List<string>();
        for (int i = 0; i < 5; i++)
        {
            var mailmark = new MailmarkCodetext
            {
                Format = 4,
                VersionID = 1,
                Class = "0",
                SupplychainID = 384224,
                ItemID = 16563762 + i, // distinct ItemID per image
                DestinationPostCodePlusDPS = "EF61AH8T "
            };

            using (var generator = new ComplexBarcodeGenerator(mailmark))
            {
                // Set barcode visual density
                generator.Parameters.Barcode.XDimension.Pixels = 4;

                // Save the generated image
                string imagePath = Path.Combine(batchFolder, $"Mailmark_{i + 1}.png");
                generator.Save(imagePath, BarCodeImageFormat.Png);
                imageFiles.Add(imagePath);
            }
        }

        // Prepare CSV output with header row
        StringBuilder csvBuilder = new StringBuilder();
        csvBuilder.AppendLine("FileName,Format,VersionID,Class,SupplychainID,ItemID,DestinationPostCodePlusDPS");

        // Iterate over each generated image, decode the Mailmark barcode, and append data to CSV
        foreach (string filePath in imageFiles)
        {
            if (!File.Exists(filePath))
                continue;

            try
            {
                using (var reader = new BarCodeReader(filePath, DecodeType.Mailmark))
                {
                    foreach (var result in reader.ReadBarCodes())
                    {
                        var decoded = ComplexCodetextReader.TryDecodeMailmark(result.CodeText);
                        if (decoded != null)
                        {
                            csvBuilder.AppendLine($"{Path.GetFileName(filePath)},{decoded.Format},{decoded.VersionID},{decoded.Class},{decoded.SupplychainID},{decoded.ItemID},{decoded.DestinationPostCodePlusDPS}");
                        }
                    }
                }
            }
            catch (ArgumentException)
            {
                // Skip files that cannot be loaded as images
                continue;
            }
        }

        // Write the accumulated CSV content to a file in the batch folder
        string csvPath = Path.Combine(batchFolder, "MailmarkBatchOutput.csv");
        File.WriteAllText(csvPath, csvBuilder.ToString(), Encoding.UTF8);

        // Output locations for verification
        Console.WriteLine("Generated images and CSV are located at:");
        Console.WriteLine(batchFolder);
    }
}