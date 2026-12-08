// Title: Parallel Swiss QR Code Generation for Payment Records
// Description: Demonstrates how to generate multiple Swiss QR Code barcodes concurrently using Aspose.BarCode, improving throughput for batch payment processing.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as Swiss QR Codes. It showcases the use of ComplexBarcodeGenerator, SwissQRCodetext, and related QR settings to create payment QR codes. Developers often need to generate many QR codes quickly for invoicing or banking applications, and this pattern illustrates parallel processing with .NET's Parallel.For.
// Prompt: Implement parallel generation of Swiss QR Code barcodes for multiple payment records to boost performance.
// Tags: swiss qr code, barcode generation, parallel processing, asp.net, aspose.barcode, complexbarcodegenerator, payment

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Generates Swiss QR Code barcodes for a collection of payment records in parallel.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that prepares sample payment data, creates an output directory,
    /// and generates QR code images concurrently.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the generated images
        string outputFolder = Path.Combine(Path.GetTempPath(), "SwissQRBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Define a list of sample payment records to be encoded
        var payments = new List<PaymentRecord>
        {
            new PaymentRecord
            {
                CreditorName = "John Doe",
                CreditorCountryCode = "CH",
                Account = "CH9300762011623852957",
                Amount = 150.00m,
                Currency = "CHF",
                Reference = "2100000000000000000000001"
            },
            new PaymentRecord
            {
                CreditorName = "John Doe",
                CreditorCountryCode = "CH",
                Account = "CH9300762011623852957",
                Amount = 250.50m,
                Currency = "CHF",
                Reference = "2100000000000000000000002"
            },
            new PaymentRecord
            {
                CreditorName = "John Doe",
                CreditorCountryCode = "CH",
                Account = "CH9300762011623852957",
                Amount = 99.99m,
                Currency = "CHF",
                Reference = "2100000000000000000000003"
            },
            new PaymentRecord
            {
                CreditorName = "John Doe",
                CreditorCountryCode = "CH",
                Account = "CH9300762011623852957",
                Amount = 500.00m,
                Currency = "CHF",
                Reference = "2100000000000000000000004"
            },
            new PaymentRecord
            {
                CreditorName = "John Doe",
                CreditorCountryCode = "CH",
                Account = "CH9300762011623852957",
                Amount = 75.25m,
                Currency = "CHF",
                Reference = "2100000000000000000000005"
            }
        };

        // Generate QR codes in parallel to improve performance
        Parallel.For(0, payments.Count, i =>
        {
            var rec = payments[i];
            var swissQr = new SwissQRCodetext();

            // Populate the Swiss QR bill data from the payment record
            swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
            swissQr.Bill.Account = rec.Account;
            swissQr.Bill.Amount = rec.Amount;
            swissQr.Bill.Currency = rec.Currency;
            swissQr.Bill.Reference = rec.Reference;
            swissQr.Bill.Creditor = new Address
            {
                Name = rec.CreditorName,
                CountryCode = rec.CreditorCountryCode
            };

            // Configure the barcode generator and save the image
            using (var generator = new ComplexBarcodeGenerator(swissQr))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
                generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;
                generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;

                string filePath = Path.Combine(outputFolder, $"SwissQR_{i + 1}.png");
                generator.Save(filePath, BarCodeImageFormat.Png);
                Console.WriteLine($"Generated: {filePath}");
            }
        });

        Console.WriteLine("All Swiss QR Code barcodes have been generated.");
    }

    // Simple DTO representing a payment record to be encoded into a QR code
    class PaymentRecord
    {
        public string CreditorName { get; set; }
        public string CreditorCountryCode { get; set; }
        public string Account { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string Reference { get; set; }
    }
}