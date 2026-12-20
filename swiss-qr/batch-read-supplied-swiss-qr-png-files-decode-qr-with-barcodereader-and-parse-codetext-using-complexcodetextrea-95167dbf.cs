// Title: Batch decode Swiss QR codes and export references to CSV
// Description: Demonstrates how to generate sample Swiss QR code images, read them with BarCodeReader, decode the complex code text, and write each bill reference to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, focusing on Swiss QR (QR‑bill) processing. It showcases the use of ComplexBarcodeGenerator for creating Swiss QR codes, BarCodeReader for QR decoding, and ComplexCodetextReader.TryDecodeSwissQR for parsing the structured data. Developers working with payment QR codes can use these APIs to automate batch reading and data extraction for financial workflows.
// Prompt: Batch read supplied Swiss QR PNG files, decode QR with BarCodeReader and parse CodeText using ComplexCodetextReader.TryDecodeSwissQR, write each Bill.Reference to references.csv.
// Tags: swissqr, qr, barcode, batch-processing, csv-output, aspose.barcode, complexbarcode, barcodereader

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates Swiss QR code images, reads them back,
/// extracts the bill reference from each QR code, and writes the references to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs generation, batch decoding, and CSV export.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // 1. Create a temporary folder to store generated Swiss QR PNG files.
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "SwissQRBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // ---------------------------------------------------------------
        // 2. Generate sample Swiss QR code images with distinct references.
        // ---------------------------------------------------------------
        var sampleReferences = new[] { "RF001", "RF002", "RF003" };
        for (int i = 0; i < sampleReferences.Length; i++)
        {
            var swissQRCode = new SwissQRCodetext
            {
                Bill = {
                    Version = SwissQRBill.QrBillStandardVersion.V2_0,
                    Account = "CH4431999123000889012",
                    Amount = 100.00m + i,
                    Currency = "CHF",
                    Reference = sampleReferences[i],
                    Creditor = new Address
                    {
                        Name = "Creditor " + (i + 1),
                        CountryCode = "CH"
                    },
                    Debtor = new Address
                    {
                        Name = "Debtor " + (i + 1),
                        CountryCode = "CH"
                    }
                }
            };

            string filePath = Path.Combine(tempFolder, $"SwissQR_{i + 1}.png");
            using (var generator = new ComplexBarcodeGenerator(swissQRCode))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
        }

        // ---------------------------------------------------------------
        // 3. Prepare a collection to hold decoded bill references.
        // ---------------------------------------------------------------
        var decodedReferences = new List<string>();

        // ---------------------------------------------------------------
        // 4. Retrieve all generated PNG files for batch processing.
        // ---------------------------------------------------------------
        string[] pngFiles = Directory.GetFiles(tempFolder, "*.png");

        foreach (string pngFile in pngFiles)
        {
            if (!File.Exists(pngFile))
                continue;

            // -----------------------------------------------------------
            // 5. Decode each PNG file using BarCodeReader for QR symbology.
            // -----------------------------------------------------------
            using (var reader = new BarCodeReader(pngFile, DecodeType.QR))
            {
                foreach (var result in reader.ReadBarCodes())
                {
                    // -------------------------------------------------------
                    // 6. Parse the complex code text to extract the Swiss QR bill.
                    // -------------------------------------------------------
                    SwissQRCodetext decoded = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                    if (decoded != null && decoded.Bill != null && !string.IsNullOrEmpty(decoded.Bill.Reference))
                    {
                        decodedReferences.Add(decoded.Bill.Reference);
                    }
                }
            }
        }

        // ---------------------------------------------------------------
        // 7. Write all collected references to a CSV file in the current directory.
        // ---------------------------------------------------------------
        string csvPath = Path.Combine(Directory.GetCurrentDirectory(), "references.csv");
        File.WriteAllLines(csvPath, decodedReferences);
    }
}