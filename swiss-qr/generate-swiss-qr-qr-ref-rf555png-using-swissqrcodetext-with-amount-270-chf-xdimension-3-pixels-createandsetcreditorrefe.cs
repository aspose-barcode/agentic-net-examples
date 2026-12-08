// Title: Generate Swiss QR code with creditor reference and amount
// Description: Demonstrates creating a Swiss QR (QR‑Bill) barcode with a specific amount, creditor reference, IBAN and structured creditor address, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, illustrating how to use the SwissQRCodetext class together with ComplexBarcodeGenerator to produce QR‑Bill compliant barcodes. Typical use cases include generating payment QR codes for invoices, receipts, or banking applications. Developers often need to set bill details such as version, account, amount, currency, reference, and creditor address before rendering the barcode image.
// Prompt: Generate Swiss QR "qr_ref_rf555.png" using SwissQRCodetext with Amount=270 CHF, XDimension=3 pixels, CreateAndSetCreditorReference("5666777"); use synthetic IBAN CH9300762011623852957 and a complete structured creditor address.
// Tags: swissqr,barcode generation,png,aspose.barcode,complexbarcode,swissqrcodetext,creditorreference,amount,iban,address

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Swiss QR (QR‑Bill) barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Prepares bill data, creates the QR code, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Prepare Swiss QR code data
        SwissQRCodetext swissQr = new SwissQRCodetext();

        // Set bill version, account (IBAN), amount, currency, and reference
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissQr.Bill.Account = "CH9300762011623852957";
        swissQr.Bill.Amount = 270m;
        swissQr.Bill.Currency = "CHF";
        swissQr.Bill.Reference = "5666777";

        // Define the creditor's structured address
        swissQr.Bill.Creditor = new Address
        {
            Name = "Creditor Name",
            Street = "Creditor Street",
            HouseNo = "1A",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };

        // Generate the barcode using ComplexBarcodeGenerator
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(swissQr))
        {
            // Set the X-dimension (module size) to 3 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Determine the output file path in the current directory
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_ref_rf555.png");

            // Save the generated QR code as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);

            // Inform the user where the file was saved
            Console.WriteLine($"Swiss QR code saved to: {outputPath}");
        }
    }
}