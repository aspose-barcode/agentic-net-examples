// Title: Generate Swiss QR Code with Creditor Reference and Structured Address
// Description: Demonstrates creating a Swiss QR Code barcode with a specific amount, currency, creditor reference, and a full creditor address, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as Swiss QR. It showcases the use of SwissQRCodetext, ComplexBarcodeGenerator, and related address classes to build payment QR codes, a common requirement for financial applications that need to produce QR-based invoices or payment slips.
// Prompt: Generate Swiss QR "qr_ref_rf123.png" using SwissQRCodetext with Amount=240 CHF, XDimension=3 pixels, CreateAndSetCreditorReference("34567890"); use synthetic IBAN CH9300762011623852957 and a complete structured creditor address.
// Tags: swissqr, barcode, generation, png, aspose.barcode, complexbarcodegenerator, address

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Swiss QR Code barcode with a creditor reference,
/// structured creditor address, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Builds the Swiss QR Code data, configures the barcode generator,
    /// and writes the resulting image to disk.
    /// </summary>
    static void Main()
    {
        // Initialize Swiss QR Code text object and set bill details
        SwissQRCodetext swissQr = new SwissQRCodetext();
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0; // Use QR bill version 2.0
        swissQr.Bill.Account = "CH9300762011623852957";                // Synthetic IBAN
        swissQr.Bill.Amount = 240m;                                    // Amount in CHF
        swissQr.Bill.Currency = "CHF";                                 // Currency code
        swissQr.Bill.Reference = "34567890";                           // Creditor reference

        // Define the creditor's structured address
        swissQr.Bill.Creditor = new Address
        {
            Name = "John Doe",
            Street = "Main Street",
            HouseNo = "1",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };

        // Create the barcode generator with the Swiss QR text
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(swissQr))
        {
            // Set the X-dimension (module size) to 3 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Save the generated barcode as a PNG image
            generator.Save("qr_ref_rf123.png", BarCodeImageFormat.Png);
        }

        // Inform the user that the image has been generated
        Console.WriteLine("Swiss QR code generated: qr_ref_rf123.png");
    }
}