// Title: Generate Swiss QR Code with Structured Creditor Address
// Description: Demonstrates how to create a Swiss QR Code (QR‑bill) using Aspose.BarCode, set amount, currency, and a full creditor address, then save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as Swiss QR Codes (QR‑bills). It showcases the use of SwissQRCodetext, ComplexBarcodeGenerator, and related parameter settings. Typical scenarios include generating payment QR codes for Swiss banking, where developers need to embed structured creditor data, amount, and currency into a scannable image.
// Prompt: Generate Swiss QR "qr_lugano.png" using SwissQRCodetext with Amount=190 CHF, XDimension=4 pixels, creditor town "Lugano"; use synthetic IBAN CH9300762011623852957 and a complete structured creditor address.
// Tags: swiss-qr, barcode-generation, png, aspose-barcode, complexbarcodegenerator, qr-bill

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Swiss QR Code (QR‑bill) with a fully structured creditor address
/// and saves it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the QR code and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_lugano.png");

        // Create a SwissQRCodetext instance and populate the QR‑bill data.
        SwissQRCodetext swissQRCode = new SwissQRCodetext();

        // Set the QR‑bill version (V2.0 is the current standard).
        swissQRCode.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;

        // Assign the synthetic IBAN, amount, and currency for the payment.
        swissQRCode.Bill.Account = "CH9300762011623852957";
        swissQRCode.Bill.Amount = 190m;
        swissQRCode.Bill.Currency = "CHF";

        // Provide a complete structured creditor address (required for Swiss QR‑bills).
        swissQRCode.Bill.Creditor = new Address
        {
            Name = "Lugano Corp",
            Street = "Via Lugano",
            HouseNo = "1",
            PostalCode = "6900",
            Town = "Lugano",
            CountryCode = "CH"
        };

        // Initialize the ComplexBarcodeGenerator with the prepared Swiss QR code data.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(swissQRCode))
        {
            // Set the module size (X‑dimension) to 4 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the PNG file has been saved.
        Console.WriteLine($"Swiss QR Code saved to: {outputPath}");
    }
}