// Title: Serialize Swiss QR Code Text to XML and Generate PNG Barcode
// Description: Demonstrates creating a Swiss QR Code payment payload, generating a QR barcode image, and exporting the generation state to XML for archival storage.
// Category-Description: This example belongs to the Aspose.BarCode generation and serialization category, showcasing how to use the BarcodeGenerator, SwissQRCodetext, and related classes to produce QR codes for payment scenarios. Typical use cases include creating Swiss QR payment codes, saving the barcode image, and persisting the generation parameters as XML for later retrieval or auditing. Developers working with financial QR codes often need to serialize the barcode configuration for compliance and backup purposes.
// Prompt: Serialize the SwissQRCodetext object to XML for archival storage of payment information.
// Tags: barcode, swissqr, qr, xml, png, serialization, aspose.barcode, payment, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a Swiss QR Code, generates a PNG image, and exports the generation state to XML.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Builds the Swiss QR payload, saves the barcode image, and writes the generator state to an XML file.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare output directory and file paths
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);
        string imagePath = Path.Combine(outputDir, "SwissQR.png");
        string xmlPath = Path.Combine(outputDir, "SwissQR.xml");

        // --------------------------------------------------------------------
        // Create and populate the Swiss QR Code text object with required fields
        // --------------------------------------------------------------------
        SwissQRCodetext swissQr = new SwissQRCodetext();
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissQr.Bill.Account = "CH9300762011623852957";
        swissQr.Bill.Amount = 199.95m;
        swissQr.Bill.Currency = "CHF";
        swissQr.Bill.Creditor.Name = "John Doe";
        swissQr.Bill.Creditor.CountryCode = "CH";

        // --------------------------------------------------------------------
        // Retrieve the plain codetext string that will be encoded into the QR barcode
        // --------------------------------------------------------------------
        string plainCodeText = swissQr.GetConstructedCodetext();

        // --------------------------------------------------------------------
        // Generate the QR barcode, save it as PNG, and export the generator state to XML
        // --------------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, plainCodeText))
        {
            // Set the module size (pixel dimension) for the QR code
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the barcode image to the specified PNG file
            generator.Save(imagePath, BarCodeImageFormat.Png);

            // Export the complete generation configuration to an XML file for archival
            generator.ExportToXml(xmlPath);
        }

        // --------------------------------------------------------------------
        // Inform the user about the locations of the generated files
        // --------------------------------------------------------------------
        Console.WriteLine($"Swiss QR barcode image saved to: {imagePath}");
        Console.WriteLine($"Generation state exported to XML: {xmlPath}");
    }
}