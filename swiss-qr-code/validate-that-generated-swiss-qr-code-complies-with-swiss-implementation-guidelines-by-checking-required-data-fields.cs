// Title: Generate and Validate Swiss QR Code using Aspose.BarCode
// Description: Demonstrates creating a Swiss QR Code with required bill fields, saving it as PNG, and verifying compliance with Swiss Implementation Guidelines by decoding and checking mandatory data.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation and recognition category. It showcases the use of ComplexBarcodeGenerator, SwissQRCodetext, and BarCodeReader to produce and validate Swiss QR Codes, a common requirement for Swiss payment standards. Developers often need to generate QR codes for invoices and then ensure they contain all mandatory fields before processing payments.
/// Prompt: Validate that the generated Swiss QR Code complies with Swiss Implementation Guidelines by checking required data fields.
/// Tags: swissqr, barcode, generation, recognition, validation, aspose.barcode, complexbarcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a Swiss QR Code, saves it, and validates its contents.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Swiss QR Code, saves it to a temporary file, decodes it,
    /// and validates required fields according to Swiss QR Code guidelines.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system's temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "SwissQR.png");

        // Build the Swiss QR Code payload with all mandatory bill information.
        var swissQr = new SwissQRCodetext();
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissQr.Bill.Account = "CH4431999123000889012";
        swissQr.Bill.Amount = 1000.25m;
        swissQr.Bill.Currency = "CHF";
        swissQr.Bill.Reference = "210000000003139471430009017";

        // Populate creditor address details.
        swissQr.Bill.Creditor = new Address
        {
            Name = "Muster & Söhne",
            Street = "Musterstrasse",
            HouseNo = "12b",
            PostalCode = "8200",
            Town = "Zürich",
            CountryCode = "CH"
        };

        // Populate debtor address details.
        swissQr.Bill.Debtor = new Address
        {
            Name = "Muster AG",
            Street = "Musterstrasse",
            HouseNo = "1",
            PostalCode = "3030",
            Town = "Bern",
            CountryCode = "CH"
        };

        // Generate the barcode image using the complex barcode generator.
        using (var generator = new ComplexBarcodeGenerator(swissQr))
        {
            // Set visual parameters: module size and QR encoding mode.
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated image as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was created successfully.
        if (!File.Exists(outputPath))
        {
            Console.WriteLine("Failed to generate Swiss QR Code image.");
            return;
        }

        // Decode the saved QR Code and validate its content.
        using (var reader = new BarCodeReader(outputPath, DecodeType.QR))
        {
            bool anyResult = false;

            // Iterate through all detected barcodes (should be only one).
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                anyResult = true;

                // Attempt to parse the decoded text as a Swiss QR structure.
                var decoded = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                if (decoded == null)
                {
                    Console.WriteLine("Decoding failed: result is null.");
                    continue;
                }

                bool isValid = true;

                // Validate each required field according to the Swiss guidelines.
                if (decoded.Bill.Version != SwissQRBill.QrBillStandardVersion.V2_0)
                {
                    Console.WriteLine("Invalid version.");
                    isValid = false;
                }
                if (string.IsNullOrWhiteSpace(decoded.Bill.Account))
                {
                    Console.WriteLine("Account is missing.");
                    isValid = false;
                }
                if (decoded.Bill.Amount <= 0)
                {
                    Console.WriteLine("Amount must be positive.");
                    isValid = false;
                }
                if (decoded.Bill.Currency != "CHF")
                {
                    Console.WriteLine("Currency must be CHF.");
                    isValid = false;
                }
                if (string.IsNullOrWhiteSpace(decoded.Bill.Reference))
                {
                    Console.WriteLine("Reference is missing.");
                    isValid = false;
                }
                if (decoded.Bill.Creditor == null ||
                    string.IsNullOrWhiteSpace(decoded.Bill.Creditor.Name) ||
                    string.IsNullOrWhiteSpace(decoded.Bill.Creditor.CountryCode))
                {
                    Console.WriteLine("Creditor information is incomplete.");
                    isValid = false;
                }
                if (decoded.Bill.Debtor == null ||
                    string.IsNullOrWhiteSpace(decoded.Bill.Debtor.Name))
                {
                    Console.WriteLine("Debtor information is incomplete.");
                    isValid = false;
                }

                // Output validation result.
                Console.WriteLine(isValid ? "Swiss QR Code validation passed." : "Swiss QR Code validation failed.");
            }

            // If no barcode was detected, inform the user.
            if (!anyResult)
            {
                Console.WriteLine("No barcode detected in the image.");
            }
        }
    }
}