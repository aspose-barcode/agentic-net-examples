// Title: Generate Swiss QR Code with Minimum Amount
// Description: Demonstrates creating a Swiss QR bill barcode with a small amount (0.01 CHF) and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on Swiss QR bill creation using the ComplexBarcodeGenerator and SwissQRCodetext classes. It shows how to configure bill details such as account, amount, currency, reference, and creditor address, then render the QR code to an image. Developers working with payment QR codes can use this pattern to integrate Swiss QR bill generation into .NET applications.
// Prompt: Generate Swiss QR "qr_min_amount.png" using SwissQRCodetext with Amount=0.01 CHF, XDimension=2 pixels, amount 0.01 CHF, CreateAndSetCreditorReference("N001"); use synthetic IBAN CH9300762011623852957 and a complete structured creditor address.
// Tags: swiss qr, barcode generation, png, complexbarcodegenerator, swissqrcodetext

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Swiss QR bill barcode with a minimal amount and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Builds the QR code data, configures rendering parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Initialize Swiss QR code text object and populate bill details.
        SwissQRCodetext swissQRCode = new SwissQRCodetext();
        swissQRCode.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0; // Use QR bill version 2.0
        swissQRCode.Bill.Account = "CH9300762011623852957";               // Synthetic IBAN
        swissQRCode.Bill.Amount = 0.01m;                                 // Amount in CHF
        swissQRCode.Bill.Currency = "CHF";                               // Currency code
        swissQRCode.Bill.Reference = "N001";                             // Creditor reference

        // Set creditor (payee) address using a structured address object.
        swissQRCode.Bill.Creditor = new Address
        {
            Name = "Creditor Name",
            Street = "Main Street",
            HouseNo = "1",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };

        // Create the barcode generator with the prepared Swiss QR code data.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(swissQRCode))
        {
            // Configure the size of a single module (pixel) in the QR code.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Render and save the QR code as a PNG image.
            generator.Save("qr_min_amount.png", BarCodeImageFormat.Png);
        }

        // Inform the user that the image has been generated.
        Console.WriteLine("Swiss QR code generated: qr_min_amount.png");
    }
}