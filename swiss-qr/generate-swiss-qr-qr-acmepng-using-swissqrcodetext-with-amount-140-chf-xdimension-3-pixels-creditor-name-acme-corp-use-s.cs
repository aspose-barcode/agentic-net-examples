// Title: Generate Swiss QR Code with Aspose.BarCode
// Description: Demonstrates creating a Swiss QR bill barcode using Aspose.BarCode, configuring amount, creditor information, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as Swiss QR bills. It showcases the use of SwissQRCodetext, SwissQRBill, Address, and ComplexBarcodeGenerator classes to build a structured QR payment code. Typical use cases include generating payment QR codes for invoices, receipts, or banking applications where developers need to produce compliant Swiss QR bill images.
// Prompt: Generate Swiss QR "qr_acme.png" using SwissQRCodetext with Amount=140 CHF, XDimension=3 pixels, creditor name "ACME Corp"; use synthetic IBAN CH9300762011623852957 and a complete structured creditor address.
// Tags: swissqr, barcode, generation, png, aspose.barcode, complexbarcodegenerator, qr

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a Swiss QR bill barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the QR code and writes status messages to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        try
        {
            // Initialize Swiss QR code data container
            var swissQRCode = new SwissQRCodetext();

            // Configure the QR bill version and payment details
            swissQRCode.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
            swissQRCode.Bill.Account = "CH9300762011623852957";
            swissQRCode.Bill.Amount = 140m;
            swissQRCode.Bill.Currency = "CHF";

            // Set creditor address information
            swissQRCode.Bill.Creditor = new Address
            {
                Name = "ACME Corp",
                Street = "Main Street",
                HouseNo = "1",
                PostalCode = "8000",
                Town = "Zurich",
                CountryCode = "CH"
            };

            // Create a generator for complex barcodes using the prepared Swiss QR data
            using (var generator = new ComplexBarcodeGenerator(swissQRCode))
            {
                // Define the module size (X‑dimension) in pixels
                generator.Parameters.Barcode.XDimension.Pixels = 3f;

                // Save the generated barcode image as PNG
                generator.Save("qr_acme.png", BarCodeImageFormat.Png);
            }

            Console.WriteLine("Swiss QR code generated: qr_acme.png");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}