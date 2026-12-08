// Title: Batch generation of Swiss QR Code barcodes for invoice CSV data
// Description: Demonstrates how to read invoice information from a CSV file and create Swiss QR Code images for each invoice using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as Swiss QR Codes. It showcases the use of ComplexBarcodeGenerator, SwissQRCodetext, and related address structures to produce QR bill images, a common requirement for financial document automation. Developers often need to batch‑process invoices, generate QR codes, and save them in image formats for integration with accounting systems.
// Prompt: Create a batch process to generate Swiss QR Code images for invoices listed in a CSV file.
// Tags: barcode, swissqr, batch, csv, invoice, image, png, aspose.barcode, complexbarcodegenerator

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Program that reads invoice data from a CSV file and generates Swiss QR Code images for each invoice.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional CSV file path argument, creates a sample CSV if missing,
    /// and generates PNG images of Swiss QR Codes in a temporary output folder.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument can be the path to the CSV file.</param>
    static void Main(string[] args)
    {
        // Determine CSV path: use argument if supplied, otherwise a default temporary file.
        string csvPath = args.Length > 0 ? args[0] : Path.Combine(Path.GetTempPath(), "SwissQRInvoices.csv");
        Console.WriteLine($"Reading invoices from: {csvPath}");

        // If the CSV does not exist, create a sample file with header and two example rows.
        if (!File.Exists(csvPath))
        {
            var sampleLines = new List<string>
            {
                "InvoiceNumber,Account,Amount,Currency,Reference,CreditorName,CreditorStreet,CreditorHouseNo,CreditorPostalCode,CreditorTown,CreditorCountryCode,DebtorName,DebtorStreet,DebtorHouseNo,DebtorPostalCode,DebtorTown,DebtorCountryCode",
                "1,CH4431999123000889012,199.95,CHF,210000000003139471430009017,Muster & Söhne,Musterstrasse,12b,8200,Zürich,CH,Muster AG,Musterstrasse,1,3030,Bern,CH",
                "2,CH4431999123000889012,250.00,CHF,210000000003139471430009018,Example Corp,Example Street,5,1000,Zurich,CH,Client Ltd,Client Street,10,2000,Bern,CH"
            };
            File.WriteAllLines(csvPath, sampleLines);
        }

        // Create a unique temporary folder for the generated QR code images.
        string outputFolder = Path.Combine(Path.GetTempPath(), "SwissQRBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);
        Console.WriteLine($"Generating QR images into: {outputFolder}");

        // Load all lines from the CSV file.
        string[] lines = File.ReadAllLines(csvPath);
        if (lines.Length <= 1)
        {
            Console.WriteLine("No invoice data found.");
            return;
        }

        // Process each data line (skip header at index 0).
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrWhiteSpace(line))
                continue; // Skip empty lines.

            string[] parts = line.Split(',');

            // Ensure the line contains the expected number of columns.
            if (parts.Length < 17)
            {
                Console.WriteLine($"Skipping malformed line {i + 1}");
                continue;
            }

            try
            {
                // Extract and trim individual fields.
                string invoiceNumber = parts[0].Trim();
                string account = parts[1].Trim();
                string amountStr = parts[2].Trim();
                string currency = parts[3].Trim();
                string reference = parts[4].Trim();

                // Build creditor address object.
                var creditor = new Address
                {
                    Name = parts[5].Trim(),
                    Street = parts[6].Trim(),
                    HouseNo = parts[7].Trim(),
                    PostalCode = parts[8].Trim(),
                    Town = parts[9].Trim(),
                    CountryCode = parts[10].Trim()
                };

                // Build debtor address object.
                var debtor = new Address
                {
                    Name = parts[11].Trim(),
                    Street = parts[12].Trim(),
                    HouseNo = parts[13].Trim(),
                    PostalCode = parts[14].Trim(),
                    Town = parts[15].Trim(),
                    CountryCode = parts[16].Trim()
                };

                // Configure Swiss QR Code data.
                var swissQRCode = new SwissQRCodetext();
                swissQRCode.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
                swissQRCode.Bill.Account = account;
                swissQRCode.Bill.Amount = decimal.Parse(amountStr, System.Globalization.CultureInfo.InvariantCulture);
                swissQRCode.Bill.Currency = currency;
                swissQRCode.Bill.Reference = reference;
                swissQRCode.Bill.Creditor = creditor;
                swissQRCode.Bill.Debtor = debtor;

                // Generate the barcode image.
                using (var generator = new ComplexBarcodeGenerator(swissQRCode))
                {
                    generator.Parameters.Barcode.XDimension.Pixels = 4; // Set pixel density.
                    string outputPath = Path.Combine(outputFolder, $"Invoice_{invoiceNumber}.png");
                    generator.Save(outputPath, BarCodeImageFormat.Png);
                    Console.WriteLine($"Generated: {outputPath}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing line {i + 1}: {ex.Message}");
            }
        }
    }
}