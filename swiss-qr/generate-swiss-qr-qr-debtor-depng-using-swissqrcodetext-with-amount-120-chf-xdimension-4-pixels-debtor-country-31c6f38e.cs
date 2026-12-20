// Title: Generate Swiss QR Code with debtor address in Germany and save as PNG
// Description: Demonstrates creating a Swiss QR bill barcode using Aspose.BarCode, setting amount, currency, creditor and debtor addresses, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as Swiss QR codes. It showcases the use of SwissQRCodetext, ComplexBarcodeGenerator, and related parameter settings to produce QR bills, a common requirement for financial applications that need to encode payment information in a standardized format.
// Prompt: Generate Swiss QR "qr_debtor_de.png" using SwissQRCodetext with Amount=120 CHF, XDimension=4 pixels, debtor country DE; use synthetic IBAN CH9300762011623857 and a complete structured creditor address. Supply a complete structured debtor address.
// Tags: swiss qr, barcode generation, png, aspose.barcode, complexbarcodegenerator, swissqrcodetext

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Swiss QR bill barcode with a German debtor address
/// and saves it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the QR code and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_debtor_de.png");

        // Initialize the Swiss QR code data container.
        SwissQRCodetext swissQr = new SwissQRCodetext();

        // Set basic bill information: version, IBAN, amount, and currency.
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissQr.Bill.Account = "CH9300762011623852957";
        swissQr.Bill.Amount = 120m;
        swissQr.Bill.Currency = "CHF";

        // Populate the creditor (Swiss) address fields.
        swissQr.Bill.Creditor = new Address
        {
            Name = "Creditor AG",
            Street = "Musterstrasse",
            HouseNo = "10",
            PostalCode = "8000",
            Town = "Zürich",
            CountryCode = "CH"
        };

        // Populate the debtor (German) address fields.
        swissQr.Bill.Debtor = new Address
        {
            Name = "Debtor GmbH",
            Street = "Beispielweg",
            HouseNo = "5A",
            PostalCode = "10115",
            Town = "Berlin",
            CountryCode = "DE"
        };

        // Create the barcode generator with the prepared Swiss QR data.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(swissQr))
        {
            // Configure visual parameters: set module size and QR encoding mode.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the PNG file has been saved.
        Console.WriteLine($"Swiss QR code saved to: {outputPath}");
    }
}