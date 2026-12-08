// Title: Generate Swiss QR Code and Save as PNG
// Description: Demonstrates how to create a Swiss QR Code (QR-bill) using Aspose.BarCode, configure its appearance, and save the resulting image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, showcasing the use of ComplexBarcodeGenerator with SwissQRCodetext. Developers commonly generate QR-bill barcodes for Swiss payment standards, customize encoding settings, and output images for web or file storage. The snippet highlights key API classes such as SwissQRCodetext, ComplexBarcodeGenerator, and BarCodeImageFormat, useful for payment processing and invoicing solutions.
// Prompt: Integrate Swiss QR Code generation into an ASP.NET MVC controller action returning the barcode image as HTTP response.
// Tags: swiss qr code, barcode generation, png, asp.net mvc, aspose.barcode, complexbarcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generation of a Swiss QR Code (QR‑bill) using Aspose.BarCode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that builds the QR‑bill data, configures the generator, and writes the image to a temporary file.
    /// </summary>
    static void Main()
    {
        // NOTE: The original task describes an ASP.NET MVC controller.
        // In this console environment we generate the Swiss QR Code image
        // and write it to a temporary file, then output the file path.

        // Create Swiss QR Code data structure and populate bill details
        SwissQRCodetext swissQr = new SwissQRCodetext();
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissQr.Bill.Account = "CH4431999123000889012";
        swissQr.Bill.Amount = 1000.25m;
        swissQr.Bill.Currency = "CHF";
        swissQr.Bill.Reference = "210000000003139471430009017";

        // Set creditor (payee) address information
        swissQr.Bill.Creditor = new Address
        {
            Name = "Muster & Söhne",
            Street = "Musterstrasse",
            HouseNo = "12b",
            PostalCode = "8200",
            Town = "Zürich",
            CountryCode = "CH"
        };

        // Set debtor (payer) address information
        swissQr.Bill.Debtor = new Address
        {
            Name = "Muster AG",
            Street = "Musterstrasse",
            HouseNo = "1",
            PostalCode = "3030",
            Town = "Bern",
            CountryCode = "CH"
        };

        // Initialize the complex barcode generator with the Swiss QR data
        using (var generator = new ComplexBarcodeGenerator(swissQr))
        {
            // Adjust visual appearance and encoding settings
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;

            // Save the generated barcode to a memory stream in PNG format
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                ms.Position = 0; // Reset stream position for subsequent reads

                // Write the PNG data to a temporary file
                string outputPath = Path.Combine(Path.GetTempPath(), "SwissQR.png");
                using (var file = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    ms.CopyTo(file);
                }

                // Inform the user where the image was saved
                Console.WriteLine("Swiss QR Code image saved to: " + outputPath);

                // Optionally output a Base64 representation of the PNG
                string base64 = Convert.ToBase64String(ms.ToArray());
                Console.WriteLine("Base64 PNG:");
                Console.WriteLine(base64);
            }
        }
    }
}