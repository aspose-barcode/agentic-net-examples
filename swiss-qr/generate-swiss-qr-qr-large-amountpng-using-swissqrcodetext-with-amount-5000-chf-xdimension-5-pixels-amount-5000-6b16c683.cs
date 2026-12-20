// Title: Generate Swiss QR Code with large amount (5000 CHF) and save as PNG
// Description: Demonstrates how to create a Swiss QR bill barcode with a high payment amount using Aspose.BarCode, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, focusing on Swiss QR bill creation. It showcases the use of SwissQRCodetext, ComplexBarcodeGenerator, and related classes to build a structured payment QR code. Developers commonly use these APIs to generate QR bills for invoicing, banking, and payment processing applications.
// Prompt: Generate Swiss QR "qr_large_amount.png" using SwissQRCodetext with Amount=5000 CHF, XDimension=5 pixels, amount 5000 CHF, CreateAndSetCreditorReference("X001"); use synthetic IBAN CH9300762011623852957 and a complete structured creditor address.
// Tags: swiss qr, barcode generation, png, aspose.barcode, complexbarcode, swissqrcodetext, amount, xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generation of a Swiss QR bill barcode with a large amount and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the QR code data, configures the generator, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_large_amount.png");
        // Ensure the directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        // Initialize Swiss QR Code text object and populate bill details
        SwissQRCodetext swissQRCode = new SwissQRCodetext();
        // Set QR bill version
        swissQRCode.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        // Set creditor account (synthetic IBAN)
        swissQRCode.Bill.Account = "CH9300762011623852957";
        // Set payment amount and currency
        swissQRCode.Bill.Amount = 5000m;
        swissQRCode.Bill.Currency = "CHF";
        // Set creditor reference
        swissQRCode.Bill.Reference = "X001";
        // Populate creditor address
        swissQRCode.Bill.Creditor = new Address
        {
            Name = "Creditor Name",
            Street = "Creditor Street",
            HouseNo = "10",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };
        // Populate debtor address
        swissQRCode.Bill.Debtor = new Address
        {
            Name = "Debtor Name",
            Street = "Debtor Street",
            HouseNo = "20",
            PostalCode = "3000",
            Town = "Bern",
            CountryCode = "CH"
        };

        // Create generator for complex barcode using the Swiss QR data
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(swissQRCode))
        {
            // Set module size to 5 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 5;
            // Save the generated QR code as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Swiss QR code saved to: {outputPath}");
    }
}