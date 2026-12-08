// Title: Generate and Verify Swiss QR Code using Aspose.BarCode
// Description: Demonstrates creating a Swiss QR payment code, rendering it as a PNG, and validating the encoded data with the decoder.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, focusing on payment QR codes such as Swiss QR. It showcases the use of ComplexBarcodeGenerator, SwissQRCodetext, and ComplexCodetextReader to build, render, and decode QR data. Developers working with financial QR standards can use these APIs to automate bill generation and verification in .NET applications.
// Prompt: Write unit tests to verify ComplexBarcodeGenerator produces correct QR code data for given payment fields.
// Tags: barcode, qr, swissqr, complexbarcode, generation, decoding, aspnet, aspnetcore, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation and verification of a Swiss QR payment code using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that runs the Swiss QR generation test.
    /// </summary>
    static void Main()
    {
        // Execute the test that builds, renders, and validates a Swiss QR code.
        TestSwissQRGeneration();
    }

    static void TestSwissQRGeneration()
    {
        // ------------------------------------------------------------
        // 1. Prepare Swiss QR Code data using the SwissQRCodetext model.
        // ------------------------------------------------------------
        var swissQRCode = new SwissQRCodetext();
        swissQRCode.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissQRCode.Bill.Account = "CH4431999123000889012";
        swissQRCode.Bill.Amount = 1000.25m;
        swissQRCode.Bill.Currency = "CHF";
        swissQRCode.Bill.Reference = "210000000003139471430009017";

        // Set creditor address details.
        swissQRCode.Bill.Creditor = new Address
        {
            Name = "Muster & Söhne",
            Street = "Musterstrasse",
            HouseNo = "12b",
            PostalCode = "8200",
            Town = "Zürich",
            CountryCode = "CH"
        };

        // Set debtor address details.
        swissQRCode.Bill.Debtor = new Address
        {
            Name = "Muster AG",
            Street = "Musterstrasse",
            HouseNo = "1",
            PostalCode = "3030",
            Town = "Bern",
            CountryCode = "CH"
        };

        // ------------------------------------------------------------
        // 2. Retrieve the constructed codetext string for later verification.
        // ------------------------------------------------------------
        string constructedCodetext = swissQRCode.GetConstructedCodetext();

        // ------------------------------------------------------------
        // 3. Generate the barcode image into a memory stream (PNG format).
        // ------------------------------------------------------------
        using (var generator = new ComplexBarcodeGenerator(swissQRCode))
        {
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);

                // ------------------------------------------------------------
                // 4. Decode the previously constructed codetext and compare all fields.
                // ------------------------------------------------------------
                var decoded = ComplexCodetextReader.TryDecodeSwissQR(constructedCodetext);
                bool pass = decoded != null &&
                            decoded.Bill.Version == swissQRCode.Bill.Version &&
                            decoded.Bill.Account == swissQRCode.Bill.Account &&
                            decoded.Bill.Amount == swissQRCode.Bill.Amount &&
                            decoded.Bill.Currency == swissQRCode.Bill.Currency &&
                            decoded.Bill.Reference == swissQRCode.Bill.Reference &&
                            decoded.Bill.Creditor.Name == swissQRCode.Bill.Creditor.Name &&
                            decoded.Bill.Creditor.Street == swissQRCode.Bill.Creditor.Street &&
                            decoded.Bill.Creditor.HouseNo == swissQRCode.Bill.Creditor.HouseNo &&
                            decoded.Bill.Creditor.PostalCode == swissQRCode.Bill.Creditor.PostalCode &&
                            decoded.Bill.Creditor.Town == swissQRCode.Bill.Creditor.Town &&
                            decoded.Bill.Creditor.CountryCode == swissQRCode.Bill.Creditor.CountryCode &&
                            decoded.Bill.Debtor.Name == swissQRCode.Bill.Debtor.Name &&
                            decoded.Bill.Debtor.Street == swissQRCode.Bill.Debtor.Street &&
                            decoded.Bill.Debtor.HouseNo == swissQRCode.Bill.Debtor.HouseNo &&
                            decoded.Bill.Debtor.PostalCode == swissQRCode.Bill.Debtor.PostalCode &&
                            decoded.Bill.Debtor.Town == swissQRCode.Bill.Debtor.Town &&
                            decoded.Bill.Debtor.CountryCode == swissQRCode.Bill.Debtor.CountryCode;

                // ------------------------------------------------------------
                // 5. Output verification result.
                // ------------------------------------------------------------
                if (pass)
                {
                    Console.WriteLine("PASS: Swiss QR code data verified successfully.");
                }
                else
                {
                    Console.WriteLine("FAIL: Swiss QR code data verification failed.");
                }
            }
        }
    }
}