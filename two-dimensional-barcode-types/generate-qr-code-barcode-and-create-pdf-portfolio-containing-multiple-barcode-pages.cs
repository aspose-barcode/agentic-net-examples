// Title: Generate QR Code Images and Combine into a PDF Portfolio
// Description: This example creates QR Code barcodes, stores them in memory, and assembles them into a multi‑page PDF portfolio.
// Category-Description: Demonstrates Aspose.BarCode barcode generation (BarcodeGenerator, EncodeTypes.QR) together with Aspose.Pdf document creation. Typical scenarios include batch barcode creation, embedding barcodes in reports, or building PDF portfolios for distribution. Developers often need to generate barcodes on‑the‑fly, manipulate them as streams, and combine them into PDF files without writing intermediate files to disk.
// Prompt: Generate QR Code barcode and create a PDF portfolio containing multiple barcode pages.
// Tags: qr code, barcode generation, pdf, portfolio, aspose.barcode, aspose.pdf, image, memorystream

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Pdf;

/// <summary>
/// Demonstrates how to generate QR Code barcodes and embed them into a multi‑page PDF portfolio using Aspose libraries.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates QR codes, stores them in memory streams, and creates a PDF document where each page contains one QR code image.
    /// </summary>
    static void Main()
    {
        // -----------------------------------------------------------------
        // Prepare the output directory where the final PDF will be saved.
        // -----------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "QrPdfPortfolio");
        Directory.CreateDirectory(outputDir);

        // ---------------------------------------------------------------
        // Define the QR code texts. Evaluation mode allows a maximum of 4,
        // but we use 3 for this demonstration.
        // ---------------------------------------------------------------
        List<string> qrTexts = new List<string>
        {
            "Hello World",
            "Aspose.BarCode",
            "Sample QR"
        };

        // ---------------------------------------------------------------
        // Generate QR code images and keep them in memory streams.
        // ---------------------------------------------------------------
        List<MemoryStream> barcodeStreams = new List<MemoryStream>();
        foreach (string text in qrTexts)
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, text))
            {
                // Set foreground (barcode) and background colors.
                generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
                generator.Parameters.BackColor = Aspose.Drawing.Color.White;

                // Use the highest error correction level to improve scan reliability.
                generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;

                // Save the generated QR code as a PNG image into a memory stream.
                var ms = new MemoryStream();
                generator.Save(ms, BarCodeImageFormat.Png);
                ms.Position = 0; // Reset stream position for later reading.
                barcodeStreams.Add(ms);
            }
        }

        // ---------------------------------------------------------------
        // Create a PDF document and add each QR code image as a separate page.
        // ---------------------------------------------------------------
        string pdfPath = Path.Combine(outputDir, "QrPortfolio.pdf");
        using (var pdfDoc = new Document())
        {
            foreach (var stream in barcodeStreams)
            {
                // Add a new page to the PDF.
                var page = pdfDoc.Pages.Add();

                // Create an Aspose.Pdf.Image from the memory stream.
                var pdfImage = new Aspose.Pdf.Image { ImageStream = stream };

                // Insert the image into the page's paragraph collection.
                page.Paragraphs.Add(pdfImage);
            }

            // Save the assembled PDF portfolio to disk.
            pdfDoc.Save(pdfPath);
        }

        // ---------------------------------------------------------------
        // Clean up: dispose all memory streams to release resources.
        // ---------------------------------------------------------------
        foreach (var stream in barcodeStreams)
        {
            stream.Dispose();
        }

        Console.WriteLine($"QR code PDF portfolio created at: {pdfPath}");
    }
}