// Title: Generate Swiss QR bill barcode and save as PNG
// Description: Demonstrates creating a Swiss QR code with creditor and debtor addresses, amount, and currency using Aspose.BarCode, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode Swiss QR bill generation category. It showcases the use of SwissQRCodetext, ComplexBarcodeGenerator, and related parameter settings to produce a compliant QR bill. Typical use cases include automating invoice QR code creation for Swiss payments, where developers need to populate structured creditor/debtor data, set bill amounts, and customize rendering options.
// Prompt: Generate Swiss QR "qr_johndoe.png" using SwissQRCodetext with Amount=210 CHF, XDimension=3 pixels, debtor name "John Doe"; use synthetic IBAN CH9300762011623852957 and a complete structured creditor address. Supply a complete structured debtor address.
// Tags: swissqr, barcode, generation, png, aspose.barcode, complexbarcodegenerator, address, amount, currency

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that generates a Swiss QR bill barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the QR bill data, configures the generator, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_johndoe.png");

        // Initialize Swiss QR code text object and set bill details
        var swissQr = new SwissQRCodetext();
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissQr.Bill.Account = "CH9300762011623852957";
        swissQr.Bill.Amount = 210m;
        swissQr.Bill.Currency = "CHF";

        // Populate creditor address (structured)
        swissQr.Bill.Creditor = new Address
        {
            Name = "Acme Corp",
            Street = "Main Street",
            HouseNo = "1",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };

        // Populate debtor address (structured)
        swissQr.Bill.Debtor = new Address
        {
            Name = "John Doe",
            Street = "Elm Street",
            HouseNo = "42",
            PostalCode = "3000",
            Town = "Bern",
            CountryCode = "CH"
        };

        // Create generator with the Swiss QR code text
        using (var generator = new ComplexBarcodeGenerator(swissQr))
        {
            // Set QR code rendering options
            generator.Parameters.Barcode.XDimension.Pixels = 3f; // size of a single module
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI; // enable ECI for UTF-8
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Swiss QR code saved to {outputPath}");
    }
}