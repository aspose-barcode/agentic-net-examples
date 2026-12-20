// Title: Batch decode Swiss QR codes and export amounts to CSV
// Description: This example generates sample Swiss QR PNG files, reads each QR code using BarCodeReader, decodes the complex Swiss QR codetext, and writes the extracted bill amounts to a CSV file.
// Category-Description: Demonstrates Aspose.BarCode generation, recognition, and complex barcode handling. It uses ComplexBarcodeGenerator to create Swiss QR codes, BarCodeReader with DecodeType.QR to read them, and ComplexCodetextReader to parse the Swiss QR codetext. Typical scenarios include batch processing of payment QR codes, extracting financial data, and exporting results for reporting or integration.
// Prompt: Batch read supplied Swiss QR PNG files, decode QR with BarCodeReader and parse CodeText using ComplexCodetextReader.TryDecodeSwissQR, write each Bill.Amount to amounts.csv.
// Tags: swiss qr, barcode, batch processing, csv, aspose.barcode, complexbarcode, qr, decoding

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that generates Swiss QR code images, reads them,
/// decodes the complex codetext, and writes the bill amounts to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that performs batch generation, decoding, and CSV export of Swiss QR codes.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for generated PNG files and the CSV output.
        string tempFolder = Path.Combine(Path.GetTempPath(), "SwissQRBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate sample Swiss QR PNG files.
        List<string> qrFiles = new List<string>();
        for (int i = 1; i <= 3; i++)
        {
            string filePath = Path.Combine(tempFolder, $"SwissQR_{i}.png");

            // Build Swiss QR codetext with varying amounts.
            SwissQRCodetext swissCode = new SwissQRCodetext();
            swissCode.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
            swissCode.Bill.Account = "CH4431999123000889012";
            swissCode.Bill.Amount = 100m * i; // 100, 200, 300
            swissCode.Bill.Currency = "CHF";
            swissCode.Bill.Reference = $"21000000000{i}39471430009017";
            swissCode.Bill.Creditor = new Address
            {
                Name = "Creditor Name",
                CountryCode = "CH"
            };
            swissCode.Bill.Debtor = new Address
            {
                Name = "Debtor Name",
                CountryCode = "CH"
            };

            // Generate the QR code image using ComplexBarcodeGenerator.
            using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(swissCode))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Save(filePath, BarCodeImageFormat.Png);
            }

            qrFiles.Add(filePath);
        }

        // Prepare CSV output file.
        string csvPath = Path.Combine(tempFolder, "amounts.csv");
        using (StreamWriter csvWriter = new StreamWriter(csvPath, false))
        {
            // Write CSV header.
            csvWriter.WriteLine("Amount");

            // Process each generated QR file.
            foreach (string qrFile in qrFiles)
            {
                if (!File.Exists(qrFile))
                {
                    Console.WriteLine($"File not found: {qrFile}");
                    continue;
                }

                // Read QR code from the image.
                using (BarCodeReader reader = new BarCodeReader(qrFile, DecodeType.QR))
                {
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        // Decode the complex Swiss QR codetext.
                        SwissQRCodetext decoded = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                        if (decoded == null)
                            continue;

                        // Extract the amount and write it to the CSV.
                        decimal amount = decoded.Bill.Amount;
                        csvWriter.WriteLine(amount);
                        Console.WriteLine($"Processed {Path.GetFileName(qrFile)} - Amount: {amount}");
                    }
                }
            }
        }

        Console.WriteLine($"CSV file created at: {csvPath}");
    }
}