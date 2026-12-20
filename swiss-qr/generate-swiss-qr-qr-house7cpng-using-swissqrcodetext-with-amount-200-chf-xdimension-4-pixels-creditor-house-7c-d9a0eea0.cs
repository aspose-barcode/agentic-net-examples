// Title: Generate Swiss QR Code with creditor house number 7C
// Description: Demonstrates creating a Swiss QR bill barcode (QR code) with a specific amount, X-dimension, and creditor address, then saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on Swiss QR Bill (SwissQRCodetext) creation. It showcases the use of ComplexBarcodeGenerator, SwissQRCodetext, and related classes to encode payment information into a QR code, a common requirement for Swiss invoicing and electronic payments. Developers often need to generate QR codes with precise layout settings such as X-dimension and structured creditor data.
// Prompt: Generate Swiss QR "qr_house7c.png" using SwissQRCodetext with Amount=200 CHF, XDimension=4 pixels, creditor house "7C"; use synthetic IBAN CH9300762011623852957 and a complete structured creditor address.
// Tags: swissqr, qr, barcode, generation, png, aspose.barcode, complexbarcodegenerator, swissqrcodetext

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating a Swiss QR bill barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a Swiss QR code with specified payment details and writes it to a file.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_house7c.png");

        // Initialize Swiss QR code text with payment details
        var swissQRCode = new SwissQRCodetext();

        // Set QR bill version
        swissQRCode.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;

        // Set creditor account (IBAN)
        swissQRCode.Bill.Account = "CH9300762011623852957";

        // Set payment amount and currency
        swissQRCode.Bill.Amount = 200m;
        swissQRCode.Bill.Currency = "CHF";

        // Define creditor address with house number 7C
        swissQRCode.Bill.Creditor = new Address
        {
            Name = "Creditor Name",
            Street = "Main Street",
            HouseNo = "7C",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };

        // Generate the barcode using ComplexBarcodeGenerator
        using (var generator = new ComplexBarcodeGenerator(swissQRCode))
        {
            // Set X-dimension to 4 pixels for higher resolution
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated QR code as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user about the saved file location
        Console.WriteLine($"Swiss QR code saved to {outputPath}");
    }
}