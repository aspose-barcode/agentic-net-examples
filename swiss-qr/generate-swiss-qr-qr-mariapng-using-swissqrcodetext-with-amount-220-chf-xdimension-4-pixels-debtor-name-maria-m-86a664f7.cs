// Title: Generate Swiss QR Code with structured creditor and debtor addresses
// Description: Demonstrates creating a Swiss QR Code (QR-bill) using Aspose.BarCode, setting amount, currency, and full structured addresses, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode Swiss QR Code generation category. It showcases the use of SwissQRCodetext, ComplexBarcodeGenerator, and related parameter settings to produce QR-bill images. Developers creating payment QR codes for Swiss banking can use this pattern to configure bill details, addresses, and image output.
// Prompt: Generate Swiss QR "qr_maria.png" using SwissQRCodetext with Amount=220 CHF, XDimension=4 pixels, debtor name "Maria Müller"; use synthetic IBAN CH9300762011623852957 and a complete structured creditor address. Supply a complete structured debtor address.
// Tags: swissqr, barcode-generation, png, aspose.barcode, complexbarcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Swiss QR Code (QR‑bill) with full creditor and debtor
/// information and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds the QR‑bill data, configures the generator, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_maria.png");

        // Create a SwissQRCodetext instance and populate the bill details.
        SwissQRCodetext swissQr = new SwissQRCodetext();
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0; // Use QR‑bill version 2.0
        swissQr.Bill.Account = "CH9300762011623852957";                // Synthetic IBAN
        swissQr.Bill.Amount = 220m;                                    // Amount in CHF
        swissQr.Bill.Currency = "CHF";

        // Set the creditor (payee) address – a complete structured address.
        swissQr.Bill.Creditor = new Address
        {
            Name = "Creditor Company",
            Street = "Main Street",
            HouseNo = "10A",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };

        // Set the debtor (payer) address – a complete structured address.
        swissQr.Bill.Debtor = new Address
        {
            Name = "Maria Müller",
            Street = "Bahnhofstrasse",
            HouseNo = "5",
            PostalCode = "3000",
            Town = "Bern",
            CountryCode = "CH"
        };

        // Initialise the complex barcode generator with the Swiss QR data.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(swissQr))
        {
            // Configure module size (XDimension) to 4 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Optional: set QR encoding to UTF‑8 (ECI) to ensure proper character handling.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated QR code as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Swiss QR code saved to: {outputPath}");
    }
}