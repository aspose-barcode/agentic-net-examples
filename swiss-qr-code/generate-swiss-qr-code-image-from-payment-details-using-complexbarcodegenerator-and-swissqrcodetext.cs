// Title: Generate Swiss QR Code for Payment Using Aspose.BarCode ComplexBarcodeGenerator
// Description: Creates a Swiss QR Code image containing payment information such as account, amount, and creditor/debtor details, and saves it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, demonstrating how to use the ComplexBarcodeGenerator and SwissQRCodetext classes to produce Swiss QR Code (QR‑Bill) images. Typical use cases include automating the creation of payment QR codes for invoices and financial documents. Developers often need to configure QR‑Bill fields, set encoding options, and export the result to common image formats.
// Prompt: Generate a Swiss QR Code image from payment details using ComplexBarcodeGenerator and SwissQRCodetext.
// Tags: swiss qr code, payment, barcode generation, png, aspose.barcode, complexbarcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates how to generate a Swiss QR Code (QR‑Bill) image using Aspose.BarCode's
/// ComplexBarcodeGenerator and SwissQRCodetext classes.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Builds payment data, creates a Swiss QR Code, and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare output directory
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define full path for the generated image
        string outputPath = Path.Combine(outputDir, "SwissQRBill.png");

        // --------------------------------------------------------------------
        // Build Swiss QR Code payload (payment details)
        // --------------------------------------------------------------------
        SwissQRCodetext swissQRCode = new SwissQRCodetext();
        swissQRCode.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissQRCode.Bill.Account = "CH4431999123000889012";
        swissQRCode.Bill.Amount = 1000.25m;
        swissQRCode.Bill.Currency = "CHF";
        swissQRCode.Bill.Reference = "210000000003139471430009017";

        // Creditor (payee) address information
        swissQRCode.Bill.Creditor = new Address
        {
            Name = "Muster & Söhne",
            Street = "Musterstrasse",
            HouseNo = "12b",
            PostalCode = "8200",
            Town = "Zürich",
            CountryCode = "CH"
        };

        // Debtor (payer) address information
        swissQRCode.Bill.Debtor = new Address
        {
            Name = "Muster AG",
            Street = "Musterstrasse",
            HouseNo = "1",
            PostalCode = "3030",
            Town = "Bern",
            CountryCode = "CH"
        };

        // --------------------------------------------------------------------
        // Generate the barcode image with desired settings
        // --------------------------------------------------------------------
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(swissQRCode))
        {
            // Set module size (pixel dimension) for the QR code
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Use ECI encoding mode to support UTF‑8 characters
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated QR code as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved
        Console.WriteLine($"Swiss QR Code image saved to: {outputPath}");
    }
}