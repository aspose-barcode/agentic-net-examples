// Title: Generate Swiss QR Code with amount 99.99 EUR and save as PNG
// Description: Demonstrates creating a Swiss QR bill using Aspose.BarCode, setting amount, creditor reference, and saving the barcode as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, showcasing the use of SwissQRCodetext and ComplexBarcodeGenerator classes. Typical use cases include generating QR‑based payment slips for Swiss banking, where developers need to configure bill details, X‑dimension, and export the barcode image. Developers often reference this pattern when integrating QR payment generation into invoicing or POS systems.
// Prompt: Generate Swiss QR "qr_99eur.png" using SwissQRCodetext with Amount=99.99 EUR, XDimension=5 pixels, CreateAndSetCreditorReference("99999999"); use synthetic IBAN CH9300762011623852957 and a complete structured creditor address.
// Tags: swiss qr, barcode generation, png, aspose.barcode, complexbarcodegenerator, swissqr

using System;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Swiss QR code image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates Swiss QR bill data, configures barcode parameters, and saves the image.
    /// </summary>
    static void Main()
    {
        // Create Swiss QR Code text object and populate bill details
        SwissQRCodetext swissQr = new SwissQRCodetext();

        // Set QR bill version
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;

        // Set creditor's IBAN
        swissQr.Bill.Account = "CH9300762011623852957";

        // Set payment amount
        swissQr.Bill.Amount = 99.99m;

        // Set currency (CHF for Swiss Francs)
        swissQr.Bill.Currency = "CHF";

        // Set creditor reference
        swissQr.Bill.Reference = "99999999";

        // Define creditor address
        swissQr.Bill.Creditor = new Address
        {
            Name = "John Doe",
            Street = "Main Street",
            HouseNo = "1A",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };

        // Initialize generator with the Swiss QR text
        using (var generator = new ComplexBarcodeGenerator(swissQr))
        {
            // Set module size to 5 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 5;

            // Save barcode as PNG file
            generator.Save("qr_99eur.png", BarCodeImageFormat.Png);
        }

        // Inform user of successful generation
        Console.WriteLine("Swiss QR code generated: qr_99eur.png");
    }
}