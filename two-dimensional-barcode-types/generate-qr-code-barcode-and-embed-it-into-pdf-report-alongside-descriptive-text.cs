// Title: Generate QR Code and embed into PDF report
// Description: Demonstrates creating a QR Code barcode with Aspose.BarCode and embedding it into a PDF document using Aspose.Pdf, accompanied by descriptive text.
// Category-Description: This example belongs to the Aspose.BarCode generation and Aspose.Pdf document creation category. It showcases the use of BarcodeGenerator (Aspose.BarCode.Generation) to produce a QR Code image, and the Aspose.Pdf Document API to add text and images to a PDF. Developers often need to generate barcodes for reports, invoices, or tickets and embed them directly into PDF files for distribution.
// Prompt: Generate QR Code barcode and embed it into a PDF report alongside descriptive text.
// Tags: qr code, barcode generation, pdf embedding, aspose.barcode, aspose.pdf

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Pdf;
using Aspose.Pdf.Text;

/// <summary>
/// Example program that creates a QR Code barcode and embeds it into a PDF report with explanatory text.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates a QR Code, builds a PDF document, and saves the result.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare output directory and file path
        // --------------------------------------------------------------------
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodePdfDemo");
        Directory.CreateDirectory(tempDir);
        string pdfPath = Path.Combine(tempDir, "QrReport.pdf");

        // --------------------------------------------------------------------
        // Generate QR Code barcode and store it in a memory stream
        // --------------------------------------------------------------------
        MemoryStream barcodeStream = new MemoryStream();
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Code"))
        {
            // Set QR error correction level (Medium) and module size (6 pixels)
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;
            generator.Parameters.Barcode.XDimension.Pixels = 6f;

            // Save the barcode image as PNG into the memory stream
            generator.Save(barcodeStream, BarCodeImageFormat.Png);
        }
        // Reset stream position for reading
        barcodeStream.Position = 0;

        // --------------------------------------------------------------------
        // Create a new PDF document and add content
        // --------------------------------------------------------------------
        using (var pdfDoc = new Document())
        {
            // Add a single page to the document
            var page = pdfDoc.Pages.Add();

            // Add a title at the top of the page
            var title = new TextFragment("QR Code Report")
            {
                Position = new Position(50, 750),
                TextState = { FontSize = 18 }
            };
            page.Paragraphs.Add(title);

            // Add a descriptive paragraph below the title
            var description = new TextFragment("The following QR code was generated using Aspose.BarCode and embedded into this PDF report.")
            {
                Position = new Position(50, 720),
                TextState = { FontSize = 12 }
            };
            page.Paragraphs.Add(description);

            // Insert the QR Code image, centered with a top margin
            var pdfImage = new Aspose.Pdf.Image
            {
                ImageStream = barcodeStream,
                FixWidth = 200,
                FixHeight = 200,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new MarginInfo { Top = 20 }
            };
            page.Paragraphs.Add(pdfImage);

            // Save the assembled PDF to the specified path
            pdfDoc.Save(pdfPath);
        }

        // --------------------------------------------------------------------
        // Release resources
        // --------------------------------------------------------------------
        barcodeStream.Dispose();

        // Inform the user where the PDF was saved
        Console.WriteLine($"PDF report generated at: {pdfPath}");
    }
}