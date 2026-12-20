// Title: Generate Swiss QR Code with ECI UTF‑8 Encoding and Custom X‑Dimension
// Description: Demonstrates how to create a Swiss QR Code barcode with a 150 CHF amount, using ECI UTF‑8 encoding, a 4‑pixel X‑dimension, and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of ComplexBarcodeGenerator together with SwissQRCodetext to produce Swiss QR Code (QR‑Bill) barcodes. Typical use cases include generating payment QR codes for invoices, integrating QR‑Bill data into financial applications, and customizing barcode parameters such as X‑dimension and encoding mode. Developers often need to set bill details, creditor address, and encoding options using the SwissQRBill and QR classes.
/// Prompt: Generate Swiss QR "qr_encode_eciencoding.png" using SwissQRCodetext with Amount=150 CHF, XDimension=4 pixels, amount 150 CHF, QREncodeMode.ECI with ECIEncodings.UTF8; use synthetic IBAN CH9300762011623852957 and a complete structured creditor address.
// Tags: swiss qr, eci encoding, barcode generation, png output, aspose.barcode, complexbarcodegenerator, swissqrcodetext

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Swiss QR Code (QR‑Bill) with specific parameters
/// and saves it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the QR‑Bill data, configures the barcode
    /// generator, and writes the resulting image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_encode_eciencoding.png");

        // Build the Swiss QR Code payload with bill details and creditor address.
        var swissQr = new SwissQRCodetext();
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0; // Use QR‑Bill version 2.0.
        swissQr.Bill.Account = "CH9300762011623852957";                // Synthetic IBAN.
        swissQr.Bill.Amount = 150m;                                   // Amount in CHF.
        swissQr.Bill.Currency = "CHF";                                // Currency code.
        swissQr.Bill.Creditor = new Address
        {
            Name = "Creditor Name",
            Street = "Main Street",
            HouseNo = "1A",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };

        // Initialize the complex barcode generator with the Swiss QR payload.
        using (var generator = new ComplexBarcodeGenerator(swissQr))
        {
            // Set visual and encoding parameters.
            generator.Parameters.Barcode.XDimension.Pixels = 4;               // 4‑pixel module size.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;   // Enable ECI encoding.
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8; // Use UTF‑8 character set.

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image has been saved.
        Console.WriteLine($"Swiss QR Code saved to: {outputPath}");
    }
}