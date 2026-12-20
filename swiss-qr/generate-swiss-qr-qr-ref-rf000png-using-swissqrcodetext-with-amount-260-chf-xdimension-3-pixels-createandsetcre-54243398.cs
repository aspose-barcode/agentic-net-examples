// Title: Generate Swiss QR Code with creditor reference and address
// Description: Demonstrates creating a Swiss QR (QR‑Bill) barcode with a specific amount, IBAN, creditor reference, and full creditor address, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, focusing on Swiss QR‑Bill creation using the SwissQRCodetext and ComplexBarcodeGenerator classes. Typical use cases include generating payment QR codes for invoices and financial documents. Developers often need to set bill details such as amount, currency, account, references, and structured addresses before rendering the barcode.
// Prompt: Generate Swiss QR "qr_ref_rf000.png" using SwissQRCodetext with Amount=260 CHF, XDimension=3 pixels, CreateAndSetCreditorReference("0111222333"); use synthetic IBAN CH9300762011623852957 and a complete structured creditor address.
// Tags: swissqr, qr-bill, barcode generation, png, aspose.barcode, complexbarcode, swissqrcodetext, creditorreference, address

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generation of a Swiss QR‑Bill barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the QR‑Bill data, configures the generator, and writes the image.
    /// </summary>
    static void Main()
    {
        // Create Swiss QR Code text object and set bill details
        SwissQRCodetext swissQr = new SwissQRCodetext();

        // Set QR‑Bill version (V2.0)
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;

        // Set account (synthetic IBAN)
        swissQr.Bill.Account = "CH9300762011623852957";

        // Set payment amount and currency
        swissQr.Bill.Amount = 260m;
        swissQr.Bill.Currency = "CHF";

        // Set creditor reference in RF format
        swissQr.Bill.Reference = "RF0111222333";

        // Define complete creditor address
        swissQr.Bill.Creditor = new Address
        {
            Name = "Creditor Name",
            Street = "Creditor Street",
            HouseNo = "1A",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };

        // Initialize the complex barcode generator with the Swiss QR data
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(swissQr))
        {
            // Set X‑dimension to 3 pixels (size of the smallest module)
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Save the generated QR code as a PNG file
            generator.Save("qr_ref_rf000.png", BarCodeImageFormat.Png);
        }

        // Inform the user that the file has been created
        Console.WriteLine("Swiss QR code generated: qr_ref_rf000.png");
    }
}