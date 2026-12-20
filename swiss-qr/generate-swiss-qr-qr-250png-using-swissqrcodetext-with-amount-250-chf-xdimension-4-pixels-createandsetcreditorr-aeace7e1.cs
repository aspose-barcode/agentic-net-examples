// Title: Generate Swiss QR Code (250 CHF) and save as PNG
// Description: Demonstrates creating a Swiss QR bill barcode with a 250 CHF amount, creditor reference, and full creditor address, then exporting it to a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, showcasing how to use the SwissQRCodetext and ComplexBarcodeGenerator classes to produce Swiss QR bill barcodes. Typical use cases include generating payment QR codes for invoices and financial documents. Developers often need to set bill details such as amount, currency, creditor reference, and structured addresses before rendering the barcode to an image format.
// Prompt: Generate Swiss QR "qr_250.png" using SwissQRCodetext with Amount=250 CHF, XDimension=4 pixels, CreateAndSetCreditorReference("539007547034"); use synthetic IBAN CH9300762011623852957 and a complete structured creditor address.
// Tags: swissqr, barcode, generation, png, aspose.barcode, complexbarcode, swissqrbill

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating a Swiss QR bill barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that builds the Swiss QR code data, configures the generator, and writes the image file.
    /// </summary>
    static void Main()
    {
        // Prepare Swiss QR Code data
        SwissQRCodetext swissQr = new SwissQRCodetext();
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0; // Use QR bill version 2.0
        swissQr.Bill.Account = "CH9300762011623852957";               // Synthetic IBAN
        swissQr.Bill.Amount = 250m;                                   // Amount in CHF
        swissQr.Bill.Currency = "CHF";                                // Currency code
        swissQr.Bill.Reference = "539007547034";                      // Creditor reference

        // Creditor address (complete structured)
        swissQr.Bill.Creditor = new Address
        {
            Name = "Creditor Name",
            Street = "Main Street",
            HouseNo = "1A",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };

        // Optional debtor address (can be left empty or filled similarly)
        swissQr.Bill.Debtor = new Address
        {
            Name = "Debtor Name",
            Street = "Second Street",
            HouseNo = "2B",
            PostalCode = "3000",
            Town = "Bern",
            CountryCode = "CH"
        };

        // Generate the barcode and save as PNG
        string outputPath = "qr_250.png";
        using (var generator = new ComplexBarcodeGenerator(swissQr))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4f; // Set module size to 4 pixels
            generator.Save(outputPath, BarCodeImageFormat.Png); // Save image
        }

        Console.WriteLine($"Swiss QR code saved to {outputPath}");
    }
}