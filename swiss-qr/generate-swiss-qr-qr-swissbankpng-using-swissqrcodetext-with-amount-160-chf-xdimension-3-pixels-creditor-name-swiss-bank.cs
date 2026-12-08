// Title: Generate Swiss QR Code image using Aspose.BarCode
// Description: This example creates a Swiss QR bill barcode with a specified amount, currency, creditor details, and saves it as a PNG file.
// Category-Description: Demonstrates the use of Aspose.BarCode's ComplexBarcodeGenerator to produce Swiss QR (QR‑Bill) codes, a financial barcode standard in Switzerland. The example covers initializing SwissQRCodetext, configuring bill data, adjusting barcode dimensions, and exporting the image. Developers working with payment QR codes, invoicing, or banking integrations commonly use these APIs to generate compliant QR‑Bill graphics.
// Prompt: Generate Swiss QR "qr_swissbank.png" using SwissQRCodetext with Amount=160 CHF, XDimension=3 pixels, creditor name "Swiss Bank"; use synthetic IBAN CH9300762011623852957 and a complete structured creditor address.
// Tags: swiss qr, barcode generation, png, aspose.barcode, complexbarcode, financial, payment, qr code, swissqr, bill

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Swiss QR bill barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the QR code and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_swissbank.png");

        // Initialize Swiss QR code text and populate bill information.
        var swissQr = new SwissQRCodetext();
        // Set the QR‑Bill version to 2.0 (current standard).
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        // Set the creditor's IBAN.
        swissQr.Bill.Account = "CH9300762011623852957";
        // Set the payment amount and currency.
        swissQr.Bill.Amount = 160m;
        swissQr.Bill.Currency = "CHF";
        // Provide a complete structured creditor address.
        swissQr.Bill.Creditor = new Address
        {
            Name = "Swiss Bank",
            Street = "Bank Street",
            HouseNo = "1",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };

        // Generate the barcode using ComplexBarcodeGenerator.
        using (var generator = new ComplexBarcodeGenerator(swissQr))
        {
            // Set the X‑dimension (module size) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3;
            // Save the generated QR code as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image has been saved.
        Console.WriteLine($"Swiss QR code saved to {outputPath}");
    }
}