// Title: Generate Swiss QR Bill PDF with Embedded QR Code
// Description: This example creates a Swiss QR Bill, renders its QR code as an image, and embeds the image into a PDF document.
// Category-Description: The sample belongs to the Aspose.BarCode PDF integration category, illustrating how to use SwissQRCodetext, ComplexBarcodeGenerator, and Aspose.Pdf Document classes to produce payment QR codes for invoices. Typical scenarios include generating QR‑bill PDFs for Swiss financial transactions. Developers often need to customize QR code parameters and embed the resulting image into documents or reports.
// Prompt: Use SwissQRBill class to generate a PDF QR‑bill document embedding the generated Swiss QR Code image.
// Tags: barcode, swissqr, pdf, aspose.barcode, aspose.pdf, qr, payment, invoice

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Pdf;
using Aspose.Pdf.Text;

/// <summary>
/// Demonstrates generating a Swiss QR Bill PDF with an embedded QR code image using Aspose.BarCode and Aspose.Pdf.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the QR bill data, generates a QR code image, and saves a PDF containing the image.
    /// </summary>
    static void Main()
    {
        // Prepare output paths for the generated PDF
        string outputPdfPath = Path.Combine(Path.GetTempPath(), "SwissQRBill.pdf");
        string outputDir = Path.GetDirectoryName(outputPdfPath);
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build Swiss QR Bill data (codetext) with required fields
        SwissQRCodetext swissQr = new SwissQRCodetext();
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissQr.Bill.Account = "CH9300762011623852957";
        swissQr.Bill.Amount = 199.95m;
        swissQr.Bill.Currency = "CHF";
        swissQr.Bill.Creditor = new Address
        {
            Name = "John Doe",
            Street = "Main Street",
            HouseNo = "1",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };
        swissQr.Bill.Debtor = new Address
        {
            Name = "Acme Corp",
            Street = "Business Ave",
            HouseNo = "10",
            PostalCode = "3000",
            Town = "Bern",
            CountryCode = "CH"
        };
        swissQr.Bill.Reference = "210000000003139471430009017";

        // Generate the QR code image using ComplexBarcodeGenerator
        using (var generator = new ComplexBarcodeGenerator(swissQr))
        {
            // Configure QR code appearance and encoding
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;

            // Save the QR code to a memory stream in PNG format
            using (var barcodeStream = new MemoryStream())
            {
                generator.Save(barcodeStream, BarCodeImageFormat.Png);
                barcodeStream.Position = 0; // Reset stream position for reading

                // Create a new PDF document and embed the QR code image
                using (var pdfDoc = new Document())
                {
                    Page page = pdfDoc.Pages.Add();
                    var pdfImage = new Aspose.Pdf.Image
                    {
                        ImageStream = barcodeStream,
                        FixWidth = 150.0,
                        FixHeight = 150.0,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                        Margin = new MarginInfo { Top = 20 }
                    };
                    page.Paragraphs.Add(pdfImage);
                    pdfDoc.Save(outputPdfPath);
                }
            }
        }

        Console.WriteLine($"PDF with Swiss QR Bill saved to: {outputPdfPath}");
    }
}