// Title: Swiss QR Code Generation, XML Export, and Regeneration
// Description: Demonstrates creating a Swiss QR code, exporting its configuration to XML, deserializing the XML back into a SwissQRCodetext object, and regenerating the QR code image.
// Category-Description: This example belongs to the Aspose.BarCode suite focusing on complex barcode generation and configuration persistence. It showcases the use of BarcodeGenerator, ComplexBarcodeGenerator, and SwissQRCodetext classes to create payment QR codes, export settings to XML, and later import them for regeneration. Developers working with QR‑based payment standards often need to serialize barcode configurations for storage, transmission, or later reuse, making this pattern a common requirement.
// Prompt: Deserialize XML of SwissQRCodetext back into an object to regenerate the QR code barcode.
// Tags: qr code, xml, serialization, barcode generation, aspose.barcode, complexbarcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Swiss QR code, exports its configuration to XML,
/// deserializes the XML back into a <see cref="SwissQRCodetext"/> object, and regenerates the QR code.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the full workflow from QR code creation to regeneration.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary folder for all generated files
        string tempFolder = Path.Combine(Path.GetTempPath(), "SwissQRDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for XML configuration and PNG images
        string xmlPath = Path.Combine(tempFolder, "SwissQR.xml");
        string originalImagePath = Path.Combine(tempFolder, "SwissQR_original.png");
        string regeneratedImagePath = Path.Combine(tempFolder, "SwissQR_regenerated.png");

        // 1. Create SwissQRCodetext and populate required fields
        var swissCodetext = new SwissQRCodetext();
        swissCodetext.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissCodetext.Bill.Account = "CH9300762011623852957";
        swissCodetext.Bill.Amount = 199.95m;
        swissCodetext.Bill.Currency = "CHF";
        swissCodetext.Bill.Reference = "210000000003139471430009017";
        swissCodetext.Bill.Creditor = new Address
        {
            Name = "John Doe",
            Street = "Main Street",
            HouseNo = "1",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };
        swissCodetext.Bill.Debtor = new Address
        {
            Name = "Acme Corp",
            Street = "Business Ave",
            HouseNo = "10",
            PostalCode = "3000",
            Town = "Bern",
            CountryCode = "CH"
        };

        // 2. Generate the QR code image and export its configuration to XML
        string plainText = swissCodetext.GetConstructedCodetext();
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, plainText))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;
            generator.Save(originalImagePath, BarCodeImageFormat.Png);
            generator.ExportToXml(xmlPath);
        }

        // 3. Import the generator configuration from the previously saved XML
        using (var importedGenerator = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            // 4. Decode the plain code text back into a SwissQRCodetext object
            SwissQRCodetext decodedCodetext = ComplexCodetextReader.TryDecodeSwissQR(importedGenerator.CodeText);
            if (decodedCodetext == null)
            {
                Console.WriteLine("Failed to decode Swiss QR code text from imported generator.");
                return;
            }

            // 5. Regenerate the QR code image using the decoded object
            using (var complexGenerator = new ComplexBarcodeGenerator(decodedCodetext))
            {
                complexGenerator.Parameters.Barcode.XDimension.Pixels = 4f;
                complexGenerator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
                complexGenerator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;
                complexGenerator.Save(regeneratedImagePath, BarCodeImageFormat.Png);
            }
        }

        // Output the locations of the generated files
        Console.WriteLine("Original QR code saved to: " + originalImagePath);
        Console.WriteLine("Regenerated QR code saved to: " + regeneratedImagePath);
        Console.WriteLine("XML configuration saved to: " + xmlPath);
    }
}