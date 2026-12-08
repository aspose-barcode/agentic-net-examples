// Title: Generate Swiss QR Code with creditor and debtor details
// Description: Demonstrates how to create a Swiss QR bill barcode using Aspose.BarCode, configure payment information, and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, focusing on Swiss QR bill creation. It showcases the use of SwissQRCodetext, ComplexBarcodeGenerator, and related parameter settings to produce payment‑ready QR codes. Developers building invoicing, payment, or banking applications commonly use these APIs to embed structured payment data in QR codes.
// Prompt: Generate Swiss QR "qr_pierre.png" using SwissQRCodetext with Amount=230 CHF, XDimension=4 pixels, debtor name "Pierre Dupont"; use synthetic IBAN CH9300762011623852957 and a complete structured creditor address. Supply a complete structured debtor address.
// Tags: swissqr, barcode, generation, png, aspose.barcode, complexbarcode, qr, payment

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generation of a Swiss QR bill barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the QR code with payment details and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_pierre.png");

        // Initialize Swiss QR Code text object and set basic payment information
        SwissQRCodetext swissQRCode = new SwissQRCodetext();
        swissQRCode.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissQRCode.Bill.Account = "CH9300762011623852957";
        swissQRCode.Bill.Amount = 230m;
        swissQRCode.Bill.Currency = "CHF";

        // Define creditor (payee) structured address
        swissQRCode.Bill.Creditor = new Address
        {
            Name = "Swiss Corp",
            Street = "Bahnhofstrasse",
            HouseNo = "1",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };

        // Define debtor (payer) structured address
        swissQRCode.Bill.Debtor = new Address
        {
            Name = "Pierre Dupont",
            Street = "Rue de la Paix",
            HouseNo = "10",
            PostalCode = "1200",
            Town = "Geneva",
            CountryCode = "CH"
        };

        // Generate the barcode image with specified parameters
        using (var generator = new ComplexBarcodeGenerator(swissQRCode))
        {
            // Set module size to 4 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            // Use ECI encoding mode for QR to support UTF‑8 characters
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;
            // Save the generated QR code as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Swiss QR code saved to: {outputPath}");
    }
}