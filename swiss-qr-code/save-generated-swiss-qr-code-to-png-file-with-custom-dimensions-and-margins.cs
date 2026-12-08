// Title: Generate Swiss QR Code with custom size and margins
// Description: Demonstrates creating a Swiss QR Code (QR‑bill) using Aspose.BarCode, customizing module size and padding, and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as Swiss QR Codes. It showcases the use of ComplexBarcodeGenerator, SwissQRCodetext, and related parameter settings for dimensions, encoding, and margins. Developers often need to generate QR‑bills with specific visual requirements for printing or digital distribution.
// Prompt: Save the generated Swiss QR Code to a PNG file with custom dimensions and margins.
// Tags: swiss qr, barcode generation, png, complexbarcode, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Swiss QR Code (QR‑bill) with custom dimensions and margins and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a Swiss QR Code, configures size and padding, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "SwissQR.png");

        // Build the Swiss QR Code payload (QR‑bill data).
        SwissQRCodetext swissQr = new SwissQRCodetext();
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissQr.Bill.Account = "CH4431999123000889012";
        swissQr.Bill.Amount = 1000.25m;
        swissQr.Bill.Currency = "CHF";
        swissQr.Bill.Reference = "210000000003139471430009017";
        swissQr.Bill.Creditor = new Address
        {
            Name = "Muster & Söhne",
            Street = "Musterstrasse",
            HouseNo = "12b",
            PostalCode = "8200",
            Town = "Zürich",
            CountryCode = "CH"
        };
        swissQr.Bill.Debtor = new Address
        {
            Name = "Muster AG",
            Street = "Musterstrasse",
            HouseNo = "1",
            PostalCode = "3030",
            Town = "Bern",
            CountryCode = "CH"
        };

        // Generate the barcode with custom dimensions and margins.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(swissQr))
        {
            // Set module (pixel) size – each QR module will be 4 pixels wide.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Configure QR‑specific encoding to use UTF‑8 via ECI.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Apply uniform padding of 10 points on all sides.
            generator.Parameters.Barcode.Padding.Left.Point = 10f;
            generator.Parameters.Barcode.Padding.Top.Point = 10f;
            generator.Parameters.Barcode.Padding.Right.Point = 10f;
            generator.Parameters.Barcode.Padding.Bottom.Point = 10f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Swiss QR Code saved to: {outputPath}");
    }
}