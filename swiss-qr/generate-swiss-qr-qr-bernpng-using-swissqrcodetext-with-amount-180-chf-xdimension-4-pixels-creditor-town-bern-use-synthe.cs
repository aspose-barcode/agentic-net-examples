// Title: Generate Swiss QR Code with Aspose.BarCode
// Description: Creates a Swiss QR code image (qr_bern.png) containing a payment amount, IBAN, and full creditor address using the Aspose.BarCode library.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as Swiss QR codes. It demonstrates the use of SwissQRCodetext to build a QR bill, ComplexBarcodeGenerator to render the barcode, and BarCodeImageFormat for image output. Developers commonly use these APIs to generate payment QR codes for invoicing, banking, and point‑of‑sale applications.
// Prompt: Generate Swiss QR "qr_bern.png" using SwissQRCodetext with Amount=180 CHF, XDimension=4 pixels, creditor town "Bern"; use synthetic IBAN CH9300762011623852957 and a complete structured creditor address.
// Tags: swiss qr, barcode generation, png, aspose.barcode, complexbarcodegenerator, swissqrcodetext, payment, qr code

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Demonstrates how to generate a Swiss QR code image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Builds the QR bill data, configures the barcode generator,
    /// and saves the resulting PNG image to the current directory.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated QR code image.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_bern.png");

        // Create and populate the Swiss QR Code text object with bill details.
        SwissQRCodetext swissQr = new SwissQRCodetext();
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0; // Use QR bill version 2.0
        swissQr.Bill.Account = "CH9300762011623852957";                // Synthetic IBAN
        swissQr.Bill.Amount = 180m;                                    // Amount in CHF
        swissQr.Bill.Currency = "CHF";                                 // Currency code

        // Provide a complete creditor address required for the QR bill.
        swissQr.Bill.Creditor = new Address
        {
            Name = "Creditor Name",
            Street = "Main Street",
            HouseNo = "1",
            PostalCode = "3000",
            Town = "Bern",
            CountryCode = "CH"
        };

        // Initialize the complex barcode generator with the Swiss QR text.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(swissQr))
        {
            // Set the module size (X dimension) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR code image has been saved.
        Console.WriteLine($"Swiss QR code saved to: {outputPath}");
    }
}