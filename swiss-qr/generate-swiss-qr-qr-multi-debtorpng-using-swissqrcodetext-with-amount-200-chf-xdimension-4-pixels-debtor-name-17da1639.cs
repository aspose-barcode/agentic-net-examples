// Title: Generate Swiss QR Code with structured creditor and debtor addresses
// Description: Demonstrates creating a Swiss QR bill barcode with a specified amount, currency, and full creditor/debtor address data, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as Swiss QR codes. It showcases the use of SwissQRCodetext to build bill data, ComplexBarcodeGenerator to render the barcode, and related parameter settings like XDimension and QR encoding. Developers often need to generate QR payment codes for Swiss banking, requiring precise bill information and image output.
// Prompt: Generate Swiss QR "qr_multi_debtor.png" using SwissQRCodetext with Amount=200 CHF, XDimension=4 pixels, debtor name "José Álvarez"; use synthetic IBAN CH9300762011623852957 and a complete structured creditor address. Supply a complete structured debtor address.
// Tags: swissqr, barcode, generation, png, aspose.barcode, complexbarcodegenerator, swissqrcodetext

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Swiss QR bill barcode with full creditor and debtor information
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds the Swiss QR code data, configures rendering parameters,
    /// and writes the resulting image to the file system.
    /// </summary>
    static void Main()
    {
        // Determine the output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_multi_debtor.png");

        // Create and populate the Swiss QR code text object
        SwissQRCodetext swissQr = new SwissQRCodetext();
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0; // Use QR bill version 2.0
        swissQr.Bill.Account = "CH9300762011623852957";                // Synthetic IBAN
        swissQr.Bill.Amount = 200m;                                    // Amount in CHF
        swissQr.Bill.Currency = "CHF";

        // Populate the creditor's structured address
        swissQr.Bill.Creditor = new Address
        {
            Name = "Creditor Company",
            Street = "Main Street",
            HouseNo = "10A",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };

        // Populate the debtor's structured address, including special characters
        swissQr.Bill.Debtor = new Address
        {
            Name = "José Álvarez",
            Street = "Example Avenue",
            HouseNo = "5B",
            PostalCode = "3000",
            Town = "Bern",
            CountryCode = "CH"
        };

        // Initialize the complex barcode generator with the prepared Swiss QR data
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(swissQr))
        {
            // Set the module (pixel) size to 4 pixels for higher resolution
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Configure QR encoding to use ECI UTF-8 to support international characters
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Use the standard QR appearance (no filled bars)
            generator.Parameters.Barcode.FilledBars = false;

            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved
        Console.WriteLine($"Swiss QR code saved to: {outputPath}");
    }
}