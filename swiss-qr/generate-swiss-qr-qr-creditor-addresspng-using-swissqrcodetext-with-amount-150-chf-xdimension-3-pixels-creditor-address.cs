// Title: Generate Swiss QR Code with full creditor address
// Description: Demonstrates how to create a Swiss QR Code image that includes payment amount, currency, IBAN and a complete creditor address.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It shows how to use the SwissQRCodetext class together with ComplexBarcodeGenerator to produce Swiss QR payment codes. Typical use cases include generating QR invoices for Swiss banking, where developers need to embed structured payment data such as amount, currency, IBAN and creditor details into a PNG image.
// Prompt: Generate Swiss QR "qr_creditor_address.png" using SwissQRCodetext with Amount=150 CHF, XDimension=3 pixels, creditor address full fields; use synthetic IBAN CH9300762011623852957 and a complete structured creditor address.
// Tags: swiss qr, barcode generation, png, aspose.barcode, complexbarcode, swissqrcodetext, creditor address, amount, currency

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Program demonstrating generation of a Swiss QR Code with a full creditor address.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the QR code and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_creditor_address.png");

        // Create a SwissQRCodetext instance and populate required bill details.
        SwissQRCodetext swissQr = new SwissQRCodetext();
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0; // Use QR bill version 2.0
        swissQr.Bill.Account = "CH9300762011623852957";                // Synthetic IBAN
        swissQr.Bill.Amount = 150m;                                    // Amount in CHF
        swissQr.Bill.Currency = "CHF";                                 // Currency code
        swissQr.Bill.Creditor = new Address                           // Full creditor address
        {
            Name = "John Doe",
            Street = "Main Street",
            HouseNo = "123",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };

        // Initialize the complex barcode generator with the Swiss QR text.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(swissQr))
        {
            // Set the X-dimension (module size) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Save the generated QR code as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Swiss QR code saved to: {outputPath}");
    }
}