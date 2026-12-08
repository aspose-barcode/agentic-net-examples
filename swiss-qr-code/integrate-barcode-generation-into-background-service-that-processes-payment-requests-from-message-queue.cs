// Title: Generate Swiss QR Code Barcodes for Payment Requests
// Description: Demonstrates creating Swiss QR‑code barcodes from payment data and saving them as PNG files.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcodes such as Swiss QR‑bills. It showcases the use of ComplexBarcodeGenerator, SwissQRCodetext, and related classes to produce QR‑code images for financial documents. Developers commonly use these APIs to automate bill payment processing, generate QR‑codes for invoices, or integrate barcode creation into backend services.
// Prompt: Integrate barcode generation into a background service that processes payment requests from a message queue.
// Tags: qr code, swiss, payment, barcode generation, aspose.barcode, complexbarcodegenerator, png, background service

using System;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Entry point for generating Swiss QR‑code barcodes from a collection of payment requests.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a PNG barcode for each payment request and writes the file name to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Sample payment requests that would normally be read from a message queue.
        var payments = new List<PaymentRequest>
        {
            new PaymentRequest
            {
                Amount = 1000.25m,
                Currency = "CHF",
                Account = "CH4431999123000889012",
                Reference = "210000000003139471430009017",
                CreditorName = "Muster & Söhne",
                CreditorStreet = "Musterstrasse",
                CreditorHouseNo = "12b",
                CreditorPostalCode = "8200",
                CreditorTown = "Zürich",
                CreditorCountryCode = "CH",
                DebtorName = "Muster AG",
                DebtorStreet = "Musterstrasse",
                DebtorHouseNo = "1",
                DebtorPostalCode = "3030",
                DebtorTown = "Bern",
                DebtorCountryCode = "CH"
            },
            new PaymentRequest
            {
                Amount = 250.00m,
                Currency = "CHF",
                Account = "CH4431999123000889012",
                Reference = "210000000003139471430009018",
                CreditorName = "Example Corp",
                CreditorStreet = "Example Street",
                CreditorHouseNo = "10",
                CreditorPostalCode = "8000",
                CreditorTown = "Zürich",
                CreditorCountryCode = "CH",
                DebtorName = "Client Ltd",
                DebtorStreet = "Client Road",
                DebtorHouseNo = "5",
                DebtorPostalCode = "4000",
                DebtorTown = "Basel",
                DebtorCountryCode = "CH"
            }
        };

        int index = 1;
        // Process each payment request and generate a corresponding QR‑code image.
        foreach (var payment in payments)
        {
            // Create a Swiss QR‑code text object and populate it with payment details.
            var swissQRCode = new SwissQRCodetext();
            swissQRCode.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
            swissQRCode.Bill.Account = payment.Account;
            swissQRCode.Bill.Amount = payment.Amount;
            swissQRCode.Bill.Currency = payment.Currency;
            swissQRCode.Bill.Reference = payment.Reference;

            // Set creditor address information.
            swissQRCode.Bill.Creditor = new Address
            {
                Name = payment.CreditorName,
                Street = payment.CreditorStreet,
                HouseNo = payment.CreditorHouseNo,
                PostalCode = payment.CreditorPostalCode,
                Town = payment.CreditorTown,
                CountryCode = payment.CreditorCountryCode
            };

            // Set debtor address information.
            swissQRCode.Bill.Debtor = new Address
            {
                Name = payment.DebtorName,
                Street = payment.DebtorStreet,
                HouseNo = payment.DebtorHouseNo,
                PostalCode = payment.DebtorPostalCode,
                Town = payment.DebtorTown,
                CountryCode = payment.DebtorCountryCode
            };

            // Generate the barcode image using the complex barcode generator.
            using (var generator = new ComplexBarcodeGenerator(swissQRCode))
            {
                // Configure visual parameters.
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
                generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;
                generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
                generator.Parameters.BackColor = Aspose.Drawing.Color.White;

                // Save the barcode as a PNG file.
                string fileName = $"payment_{index}.png";
                generator.Save(fileName, BarCodeImageFormat.Png);
                Console.WriteLine($"Generated barcode: {fileName}");
            }

            index++;
        }
    }
}

/// <summary>
/// Represents the data required to create a Swiss QR‑code bill.
/// </summary>
class PaymentRequest
{
    public decimal Amount { get; set; }
    public string Currency { get; set; }
    public string Account { get; set; }
    public string Reference { get; set; }
    public string CreditorName { get; set; }
    public string CreditorStreet { get; set; }
    public string CreditorHouseNo { get; set; }
    public string CreditorPostalCode { get; set; }
    public string CreditorTown { get; set; }
    public string CreditorCountryCode { get; set; }
    public string DebtorName { get; set; }
    public string DebtorStreet { get; set; }
    public string DebtorHouseNo { get; set; }
    public string DebtorPostalCode { get; set; }
    public string DebtorTown { get; set; }
    public string DebtorCountryCode { get; set; }
}