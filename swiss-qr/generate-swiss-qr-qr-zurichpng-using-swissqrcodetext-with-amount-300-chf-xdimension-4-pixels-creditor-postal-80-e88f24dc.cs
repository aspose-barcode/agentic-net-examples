// Title: Generate Swiss QR Code with Structured Creditor Data
// Description: This example creates a Swiss QR bill barcode using Aspose.BarCode, configures payment details such as amount, currency, and creditor address, and saves the result as a PNG image.
// Category-Description: Demonstrates the generation of complex barcodes with Aspose.BarCode, focusing on the Swiss QR bill (QR‑Bill) symbology. It showcases the use of SwissQRCodetext, ComplexBarcodeGenerator, and related parameter settings to produce payment‑ready QR codes, a common requirement for financial and invoicing applications. Developers can refer to this pattern when implementing Swiss QR payments or other structured barcode formats.
// Prompt: Generate Swiss QR "qr_zurich.png" using SwissQRCodetext with Amount=300 CHF, XDimension=4 pixels, creditor postal 8000, town Zurich; use synthetic IBAN CH9300762011623852957 and a complete structured creditor address.
// Tags: swiss qr, barcode generation, png, aspose.barcode, complexbarcodegenerator, swissqrcodetext, payment, qr code

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Swiss QR bill barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds the QR bill data, configures barcode parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_zurich.png");

        // Create a Swiss QR code text object and populate the bill information.
        var swissQr = new SwissQRCodetext();
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissQr.Bill.Account = "CH9300762011623852957";
        swissQr.Bill.Amount = 300m;
        swissQr.Bill.Currency = "CHF";

        // Define the creditor's structured address.
        swissQr.Bill.Creditor = new Address
        {
            Name = "Creditor Name",
            Street = "Main Street",
            HouseNo = "1",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };

        // Initialize the complex barcode generator with the Swiss QR text.
        using (var generator = new ComplexBarcodeGenerator(swissQr))
        {
            // Set the X-dimension (module size) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Configure QR encoding to use ECI with UTF-8 character set.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved QR code image.
        Console.WriteLine($"Swiss QR code saved to {outputPath}");
    }
}