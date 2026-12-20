// Title: Generate Swiss QR code with full debtor address and save as PNG
// Description: Demonstrates how to create a Swiss QR bill barcode using Aspose.BarCode, including a complete debtor address, and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, focusing on Swiss QR bill creation. It showcases the use of SwissQRCodetext, ComplexBarcodeGenerator, and related parameter settings to produce QR codes for payment slips. Developers often need to generate QR bills with detailed creditor and debtor information for Swiss banking standards.
// Prompt: Generate Swiss QR "qr_debtor_address.png" using SwissQRCodetext with Amount=150 CHF, XDimension=3 pixels, debtor address full fields; use synthetic IBAN CH9300762011623852957 and a complete structured creditor address. Supply a complete structured debtor address.
// Tags: swiss qr, barcode generation, png, aspose.barcode, complexbarcode, swissqr, qr code, debtor address

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Swiss QR bill barcode with full creditor and debtor addresses
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the QR code data, configures the generator,
    /// and writes the resulting image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "qr_debtor_address.png";

        // Create a Swiss QR code data object and set basic bill information.
        SwissQRCodetext swissQr = new SwissQRCodetext();
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissQr.Bill.Account = "CH9300762011623852957";
        swissQr.Bill.Amount = 150m;
        swissQr.Bill.Currency = "CHF";

        // Populate the creditor (payee) address fields.
        swissQr.Bill.Creditor = new Address
        {
            Name = "Creditor Name",
            Street = "Creditor Street",
            HouseNo = "10",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };

        // Populate the debtor (payer) address fields.
        swissQr.Bill.Debtor = new Address
        {
            Name = "Debtor Name",
            Street = "Debtor Street",
            HouseNo = "20",
            PostalCode = "3000",
            Town = "Bern",
            CountryCode = "CH"
        };

        // Initialize the complex barcode generator with the Swiss QR data.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(swissQr))
        {
            // Set visual parameters: module size, foreground and background colors.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Swiss QR code saved to {Path.GetFullPath(outputPath)}");
    }
}