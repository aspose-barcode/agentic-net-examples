// Title: Generate Swiss QR code with French creditor address
// Description: This example creates a Swiss QR bill barcode, sets amount, currency, X-dimension, and saves it as a PNG image.
// Category-Description: Demonstrates the use of Aspose.BarCode's ComplexBarcodeGenerator and SwissQRCodetext classes to produce Swiss QR payment codes. Typical scenarios include generating QR codes for invoices or payment requests, where developers need to configure bill details, creditor information, and visual parameters like X-dimension. This example belongs to the Swiss QR code generation category, useful for financial and e‑commerce applications.
// Prompt: Generate Swiss QR "qr_creditor_fr.png" using SwissQRCodetext with Amount=130 CHF, XDimension=4 pixels, creditor country FR; use synthetic IBAN CH9300762011623852957 and a complete structured creditor address.
// Tags: barcode, swissqr, qr, payment, png, aspose.barcode, complexbarcodegenerator, swissqrcodetext, generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Swiss QR code with creditor details in France and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Prepares Swiss QR bill data, configures barcode parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Prepare Swiss QR code data (bill version, account, amount, currency)
        var swissQr = new SwissQRCodetext();
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissQr.Bill.Account = "CH9300762011623852957";
        swissQr.Bill.Amount = 130m;
        swissQr.Bill.Currency = "CHF";

        // Set creditor address (France) with full structured details
        swissQr.Bill.Creditor = new Address
        {
            Name = "Creditor Name",
            Street = "Rue de Exemple",
            HouseNo = "10",
            PostalCode = "75001",
            Town = "Paris",
            CountryCode = "FR"
        };

        // Generate the barcode using ComplexBarcodeGenerator
        using (var generator = new ComplexBarcodeGenerator(swissQr))
        {
            // Set visual parameter: X-dimension of 4 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Ensure UTF-8 encoding for any text content
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Define output file path and save as PNG
            string outputPath = "qr_creditor_fr.png";
            generator.Save(outputPath, BarCodeImageFormat.Png);
            Console.WriteLine($"Swiss QR code saved to {outputPath}");
        }
    }
}