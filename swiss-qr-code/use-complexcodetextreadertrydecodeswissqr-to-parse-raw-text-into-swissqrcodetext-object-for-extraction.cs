// Title: Parse Swiss QR Code using ComplexCodetextReader.TryDecodeSwissQR
// Description: Demonstrates generating a Swiss QR Code image, then decoding it back into a SwissQRCodetext object to extract payment information.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation and recognition category. It showcases the use of ComplexBarcodeGenerator to create a Swiss QR Code, BarCodeReader to read QR images, and ComplexCodetextReader to parse the raw text into a strongly‑typed SwissQRCodetext. Developers creating or processing Swiss payment QR codes use these APIs to embed billing data in images and later retrieve it for validation or accounting.
// Prompt: Use ComplexCodetextReader.TryDecodeSwissQR to parse raw text into a SwissQRCodetext object for extraction.
// Tags: swissqr, barcode, generation, decoding, complexcodetextreader, aspose.barcode

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating and decoding a Swiss QR Code using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Swiss QR Code image, reads it back, and extracts bill data.
/// </summary>
    static void Main()
    {
        // Enable Unicode output for console to correctly display special characters.
        Console.OutputEncoding = Encoding.Unicode;

        // Create a temporary folder for the sample image.
        string tempFolder = Path.Combine(Path.GetTempPath(), "SwissQR_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "SwissQRBill.png");

        // Build Swiss QR Code data.
        var swissQRCode = new SwissQRCodetext();
        swissQRCode.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissQRCode.Bill.Account = "CH4431999123000889012";
        swissQRCode.Bill.Amount = 1000.25m;
        swissQRCode.Bill.Currency = "CHF";
        swissQRCode.Bill.Reference = "210000000003139471430009017";
        swissQRCode.Bill.Creditor = new Address
        {
            Name = "Muster & Söhne",
            Street = "Musterstrasse",
            HouseNo = "12b",
            PostalCode = "8200",
            Town = "Zürich",
            CountryCode = "CH"
        };
        swissQRCode.Bill.Debtor = new Address
        {
            Name = "Muster AG",
            Street = "Musterstrasse",
            HouseNo = "1",
            PostalCode = "3030",
            Town = "Bern",
            CountryCode = "CH"
        };

        // Generate the barcode image.
        using (var generator = new ComplexBarcodeGenerator(swissQRCode))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;
            generator.Save(imagePath);
        }

        // Verify the image was created.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create the Swiss QR Code image.");
            return;
        }

        // Read and decode the barcode from the saved image.
        using (var reader = new BarCodeReader(imagePath, DecodeType.QR))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Parse the raw QR text into a strongly‑typed SwissQRCodetext object.
                SwissQRCodetext decoded = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                if (decoded == null)
                {
                    Console.WriteLine("Unable to parse Swiss QR Code text.");
                    continue;
                }

                // Output extracted bill information.
                Console.WriteLine($"Version: {decoded.Bill.Version}");
                Console.WriteLine($"Account: {decoded.Bill.Account}");
                Console.WriteLine($"Amount: {decoded.Bill.Amount}");
                Console.WriteLine($"Currency: {decoded.Bill.Currency}");
                Console.WriteLine($"Reference: {decoded.Bill.Reference}");
                Console.WriteLine($"Creditor Name: {decoded.Bill.Creditor.Name}");
                Console.WriteLine($"Debtor Name: {decoded.Bill.Debtor.Name}");
            }
        }

        // Clean up temporary files.
        try
        {
            File.Delete(imagePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored – cleanup failure should not affect program exit.
        }
    }
}