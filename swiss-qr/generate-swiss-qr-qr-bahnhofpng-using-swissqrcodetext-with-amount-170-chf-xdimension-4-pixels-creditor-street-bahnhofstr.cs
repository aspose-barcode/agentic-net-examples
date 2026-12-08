// Title: Generate Swiss QR Code for a creditor address and amount
// Description: Demonstrates creating a Swiss QR bill barcode with a specific amount, creditor address, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on Swiss QR Bill (QR‑IBAN) creation. It shows how to use the SwissQRCodetext class together with ComplexBarcodeGenerator to configure bill data such as version, account, amount, currency, and structured creditor address, then render the barcode to an image. Developers working with payment QR codes, invoicing, or financial document automation commonly use these APIs to produce compliant Swiss QR codes.
// Prompt: Generate Swiss QR "qr_bahnhof.png" using SwissQRCodetext with Amount=170 CHF, XDimension=4 pixels, creditor street "Bahnhofstrasse"; use synthetic IBAN CH9300762011623852957 and a complete structured creditor address.
// Tags: swissqr, barcode, generation, png, aspnet, aspose.barcode, payment, qr-bill, creditor-address

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Swiss QR bill barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a Swiss QR code with predefined bill data and writes it to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "qr_bahnhof.png";

        // Initialize Swiss QR code data container.
        var swissQRCode = new SwissQRCodetext();

        // Set the QR bill version (V2.0 is the current standard).
        swissQRCode.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;

        // Provide the synthetic IBAN account number.
        swissQRCode.Bill.Account = "CH9300762011623852957";

        // Set the payment amount and currency.
        swissQRCode.Bill.Amount = 170m;
        swissQRCode.Bill.Currency = "CHF";

        // Populate the structured creditor address.
        swissQRCode.Bill.Creditor = new Address
        {
            Name = "Bahnhof AG",
            Street = "Bahnhofstrasse",
            HouseNo = "1",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };

        // Create a barcode generator using the configured Swiss QR code data.
        using (var generator = new ComplexBarcodeGenerator(swissQRCode))
        {
            // Set the module size (X dimension) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Render and save the barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Swiss QR code saved to {Path.GetFullPath(outputPath)}");
    }
}