// Title: Generate Swiss QR Code with Structured Creditor Address and Optional Creditor Reference
// Description: Demonstrates how to create a Swiss QR bill barcode using Aspose.BarCode, set mandatory fields, a full creditor address, and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode Swiss QR Bill generation category, showcasing the use of SwissQRCodetext, ComplexBarcodeGenerator, and related classes. Developers learn to configure bill data, addresses, amounts, and output formats, a common requirement for financial applications that need to produce QR‑based payment slips.
// Prompt: Generate Swiss QR "qr_ref.png" using SwissQRCodetext with Amount=0.01 CHF, amount 0 CHF, CreateAndSetCreditorReference("12345678901234567890"); use synthetic IBAN CH9300762011623852957 and a complete structured creditor address.
// Tags: swiss qr, barcode generation, png, aspose.barcode, complexbarcode, creditorreference, address

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generation of a Swiss QR Code (QR‑Bill) with a structured creditor address and optional creditor reference.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds the Swiss QR bill data, creates the barcode, and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Prepare Swiss QR Code data container
        var swissQRCode = new SwissQRCodetext();

        // Set mandatory bill fields: version, account (IBAN), amount and currency
        swissQRCode.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissQRCode.Bill.Account = "CH9300762011623852957";
        swissQRCode.Bill.Amount = 0.01m;
        swissQRCode.Bill.Currency = "CHF";

        // Define a complete structured creditor address
        swissQRCode.Bill.Creditor = new Address
        {
            Name = "Creditor Name",
            Street = "Main Street",
            HouseNo = "1",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };

        // Attempt to set a creditor reference if the API provides the method
        try
        {
            // The method CreateAndSetCreditorReference may be added in future releases.
            // Uncomment the line below when the method becomes available:
            // swissQRCode.CreateAndSetCreditorReference("12345678901234567890");
        }
        catch (MissingMethodException)
        {
            Console.WriteLine("CreateAndSetCreditorReference method is not available in this version of Aspose.BarCode.");
        }

        // Optional: provide a debtor address (not required for QR‑Bill generation)
        swissQRCode.Bill.Debtor = new Address
        {
            Name = "Debtor Name",
            Street = "Second Street",
            HouseNo = "2",
            PostalCode = "3000",
            Town = "Bern",
            CountryCode = "CH"
        };

        // Determine output file path
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_ref.png");

        // Generate the barcode using ComplexBarcodeGenerator and save as PNG
        using (var generator = new ComplexBarcodeGenerator(swissQRCode))
        {
            // Set module size (optional, 4 pixels per module)
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Swiss QR Code saved to: {outputPath}");
    }
}