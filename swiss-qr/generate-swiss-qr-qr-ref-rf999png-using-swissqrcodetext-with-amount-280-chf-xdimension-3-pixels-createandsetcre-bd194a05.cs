// Title: Generate Swiss QR Code with creditor reference and structured address
// Description: Demonstrates creating a Swiss QR Code (QR-bill) with a specific amount, IBAN, creditor reference, and full creditor address, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as Swiss QR Codes. It showcases the use of SwissQRCodetext, ComplexBarcodeGenerator, and related parameter settings to produce QR-bill images, a common requirement for financial applications that need to generate compliant payment QR codes.
// Prompt: Generate Swiss QR "qr_ref_rf999.png" using SwissQRCodetext with Amount=280 CHF, XDimension=3 pixels, CreateAndSetCreditorReference("9888777"); use synthetic IBAN CH9300762011623852957 and a complete structured creditor address.
// Tags: swiss-qr, barcode-generation, png, complexbarcodegenerator, swissqrcodetext

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a Swiss QR Code (QR‑bill) with a creditor reference,
/// structured creditor address, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the QR code and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_ref_rf999.png");

        // Initialise Swiss QR Code text object and set mandatory bill fields.
        SwissQRCodetext swissQr = new SwissQRCodetext();
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0; // Use QR‑bill version 2.0
        swissQr.Bill.Account = "CH9300762011623852957";                // Synthetic IBAN
        swissQr.Bill.Amount = 280m;                                    // Amount in CHF
        swissQr.Bill.Currency = "CHF";                                 // Currency code
        // Set creditor reference (QR reference) manually.
        swissQr.Bill.Reference = "RF9888777";

        // Populate the complete creditor address structure.
        swissQr.Bill.Creditor = new Address
        {
            Name = "Creditor Name",
            Street = "Main Street",
            HouseNo = "123",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };

        // Optional: debtor address can be set similarly if required.
        // swissQr.Bill.Debtor = new Address { ... };

        // Create the barcode generator for the complex Swiss QR Code.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(swissQr))
        {
            // Set the module (pixel) size to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Configure QR encoding to use ECI UTF‑8.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Swiss QR code saved to: {outputPath}");
    }
}