// Title: Generate Swiss QR Code as PNG Byte Array
// Description: Demonstrates creating a Swiss QR Code barcode using Aspose.BarCode, encoding payment data, and returning the image as a PNG byte array.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as Swiss QR Codes. It showcases the use of ComplexBarcodeGenerator, SwissQRCodetext, and related parameter settings to produce a QR payment slip. Developers commonly need to generate QR codes for invoicing, payment processing, or compliance with Swiss banking standards, and this snippet illustrates the typical workflow for creating and exporting the barcode as a PNG image.
/// Prompt: Create a .NET method that accepts parameters and returns a byte array of the Swiss QR Code PNG.
/// Tags: barcode, swissqr, qr, png, bytearray, aspose.barcode, generation, complexbarcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating a Swiss QR Code barcode and saving it as a PNG byte array.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a sample Swiss QR Code and writes the PNG to a temporary file.
    /// </summary>
    static void Main()
    {
        // Sample data for Swiss QR Code
        string creditorName = "John Doe";
        string account = "CH9300762011623852957";
        decimal amount = 199.95m;

        // Generate the QR code PNG as a byte array
        byte[] pngBytes = GenerateSwissQrCode(creditorName, account, amount);

        // Output the size of the generated PNG
        Console.WriteLine($"Generated Swiss QR Code PNG, size: {pngBytes.Length} bytes");

        // Write the PNG to a temporary file for verification (optional)
        string tempPath = Path.Combine(Path.GetTempPath(), "SwissQR.png");
        File.WriteAllBytes(tempPath, pngBytes);
        Console.WriteLine($"Saved PNG to: {tempPath}");
    }

    /// <summary>
    /// Creates a Swiss QR Code barcode using the provided payment details and returns the image as a PNG byte array.
    /// </summary>
    /// <param name="creditorName">Name of the creditor (payee).</param>
    /// <param name="account">IBAN account number of the creditor.</param>
    /// <param name="amount">Payment amount in CHF.</param>
    /// <returns>Byte array containing the PNG representation of the Swiss QR Code.</returns>
    static byte[] GenerateSwissQrCode(string creditorName, string account, decimal amount)
    {
        // Initialize Swiss QR Code codetext and populate required fields
        var swissQr = new SwissQRCodetext();
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissQr.Bill.Creditor.Name = creditorName;
        swissQr.Bill.Creditor.CountryCode = "CH";
        swissQr.Bill.Account = account;
        swissQr.Bill.Amount = amount;
        swissQr.Bill.Currency = "CHF";
        swissQr.Bill.Reference = string.Empty; // optional reference

        // Optional debtor information (can be omitted)
        swissQr.Bill.Debtor = new Address
        {
            Name = "Debtor Ltd.",
            CountryCode = "CH"
        };

        // Generate the barcode using ComplexBarcodeGenerator
        using (var generator = new ComplexBarcodeGenerator(swissQr))
        {
            // Set visual parameters: module size and QR encoding mode
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Save the barcode to a memory stream in PNG format
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                return ms.ToArray(); // Return the PNG bytes
            }
        }
    }
}