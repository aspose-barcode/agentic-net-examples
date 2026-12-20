// Title: Generate Swiss QR Code with Structured Creditor Information
// Description: Demonstrates creating a Swiss QR bill barcode using Aspose.BarCode, configuring amount, currency, creditor address, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as Swiss QR bills. It showcases the use of ComplexBarcodeGenerator, SwissQRCodetext, and related classes to produce payment‑ready QR codes. Developers commonly need to generate QR codes for invoicing, banking, or payment applications, requiring precise data structures and visual settings.
// Prompt: Generate Swiss QR "qr_intl_gmbh.png" using SwissQRCodetext with Amount=300 CHF, XDimension=5 pixels, creditor name "International GmbH", QREncodeMode.ECI with ECIEncodings.UTF8; use synthetic IBAN CH9300762011623852957 and a complete structured creditor address.
// Tags: swiss qr, barcode generation, aspose.barcode, png, complexbarcodegenerator, swissqr, qr code, eci encoding, payment barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Swiss QR bill barcode with detailed creditor information
/// and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Builds the Swiss QR codetext, configures the generator,
    /// and writes the barcode image to disk.
    /// </summary>
    static void Main()
    {
        // Initialize Swiss QR codetext and populate bill data
        var swissQRCode = new SwissQRCodetext();
        swissQRCode.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0; // Use QR bill version 2.0
        swissQRCode.Bill.Account = "CH9300762011623852957";                // Synthetic IBAN
        swissQRCode.Bill.Amount = 300m;                                   // Amount in CHF
        swissQRCode.Bill.Currency = "CHF";                                // Currency code

        // Set creditor address details
        swissQRCode.Bill.Creditor = new Address
        {
            Name = "International GmbH",
            Street = "Example Street",
            HouseNo = "12",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };

        // Create the barcode generator for the Swiss QR code
        using (var generator = new ComplexBarcodeGenerator(swissQRCode))
        {
            // Configure visual appearance
            generator.Parameters.Barcode.XDimension.Pixels = 5f;               // Set module size to 5 pixels
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;   // Use ECI encoding mode
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8; // Set UTF‑8 as the ECI encoding

            // Save the generated barcode as a PNG image
            generator.Save("qr_intl_gmbh.png", BarCodeImageFormat.Png);
        }

        Console.WriteLine("Swiss QR code generated: qr_intl_gmbh.png");
    }
}