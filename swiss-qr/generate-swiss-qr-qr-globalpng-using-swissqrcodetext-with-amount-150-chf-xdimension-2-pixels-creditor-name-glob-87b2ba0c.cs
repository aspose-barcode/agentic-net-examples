// Title: Generate Swiss QR Code with creditor details and save as PNG
// Description: Demonstrates creating a Swiss QR bill barcode using Aspose.BarCode, setting amount, currency, creditor address, and saving the image as PNG.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as Swiss QR codes. It showcases the use of SwissQRCodetext, ComplexBarcodeGenerator, and related parameter settings to configure bill data, QR encoding, and image output. Developers working with payment QR codes can refer to this pattern for generating compliant Swiss QR bills in .NET applications.
// Prompt: Generate Swiss QR "qr_global.png" using SwissQRCodetext with Amount=150 CHF, XDimension=2 pixels, creditor name "Global Ltd."; use synthetic IBAN CH9300762011623852957 and a complete structured creditor address.
// Tags: swissqr, barcode, generation, png, aspose.barcode, complexbarcode, qr, payment

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a Swiss QR bill barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the QR code and writes it to disk.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file name.
        string outputPath = "qr_global.png";

        // Create a Swiss QR code data object and populate bill information.
        var swissQRCode = new SwissQRCodetext();
        swissQRCode.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0; // Use QR bill version 2.0
        swissQRCode.Bill.Account = "CH9300762011623852957";                 // Synthetic IBAN
        swissQRCode.Bill.Amount = 150m;                                    // Amount in CHF
        swissQRCode.Bill.Currency = "CHF";                                 // Currency code
        swissQRCode.Bill.Creditor = new Address
        {
            Name = "Global Ltd.",
            Street = "Main Street",
            HouseNo = "1",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };

        // Initialize the complex barcode generator with the Swiss QR data.
        using (var generator = new ComplexBarcodeGenerator(swissQRCode))
        {
            // Set visual parameters: 2‑pixel module size and UTF‑8 ECI encoding.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Swiss QR code saved to {outputPath}");
    }
}