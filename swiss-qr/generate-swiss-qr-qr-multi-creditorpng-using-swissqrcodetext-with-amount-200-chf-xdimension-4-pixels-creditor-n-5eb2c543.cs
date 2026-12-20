// Title: Generate Swiss QR code with creditor details and save as PNG
// Description: This example creates a Swiss QR‑Bill using Aspose.BarCode, sets payment amount, currency, creditor address, and outputs the QR code image.
// Category-Description: Demonstrates the Aspose.BarCode complex barcode generation API for Swiss QR‑Bill (QR‑Bill) creation. It uses SwissQRCodetext to define bill data and ComplexBarcodeGenerator to render the QR code. Typical scenarios include generating payment QR codes for invoices or banking applications. Developers often need to configure bill version, account (IBAN), amount, currency, and creditor address, then customize QR parameters such as X‑dimension and encoding.
// Prompt: Generate Swiss QR "qr_multi_creditor.png" using SwissQRCodetext with Amount=200 CHF, XDimension=4 pixels, creditor name "Müller GmbH"; use synthetic IBAN CH9300762011623852957 and a complete structured creditor address.
// Tags: swiss qr, qr-bill, barcode generation, png, aspose.barcode, complexbarcode, swissqrcodetext, payment

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating a Swiss QR‑Bill and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the QR‑Bill data, configures the generator, and saves the image.
    /// </summary>
    static void Main()
    {
        // Output file name for the generated QR code image
        string outputFile = "qr_multi_creditor.png";

        // Initialize Swiss QR code data container
        var swissQRCode = new SwissQRCodetext();

        // Set bill version to the latest standard (V2.0)
        swissQRCode.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;

        // Configure payment details: IBAN, amount, and currency
        swissQRCode.Bill.Account = "CH9300762011623852957";
        swissQRCode.Bill.Amount = 200m;
        swissQRCode.Bill.Currency = "CHF";

        // Populate creditor address with full structured information
        swissQRCode.Bill.Creditor = new Address
        {
            Name = "Müller GmbH",
            Street = "Musterstrasse",
            HouseNo = "12",
            PostalCode = "8000",
            Town = "Zürich",
            CountryCode = "CH"
        };

        // Create the barcode generator using the Swiss QR code data
        using (var generator = new ComplexBarcodeGenerator(swissQRCode))
        {
            // Set QR code visual parameters: pixel size and UTF‑8 encoding
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated QR code image to the specified file
            generator.Save(outputFile);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Swiss QR code saved to: {Path.GetFullPath(outputFile)}");
    }
}