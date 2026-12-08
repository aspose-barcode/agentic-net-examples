// Title: Generate ITF-14 Barcodes with Alternating Frame Styles and Export to Multi‑Page PDF
// Description: Demonstrates creating ITF‑14 barcodes with different border styles, embedding each barcode on its own PDF page, and saving the result as a multi‑page PDF file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It shows how to use BarcodeGenerator, set barcode parameters such as X‑dimension and ITF‑14 border type, and combine generated images with Aspose.Pdf to produce a PDF document. Typical use cases include batch creation of product barcodes, packaging labels, and automated report generation where each barcode must appear on a separate page.
// Prompt: Generate ITF barcodes with alternating frame styles per row, export multi‑page PDF collection.
// Tags: itf14, barcode generation, pdf export, aspose.barcode, aspose.pdf, border styles, multi-page pdf, c#

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Pdf;

/// <summary>
/// Demonstrates generating ITF‑14 barcodes with various frame styles,
/// embedding each barcode on a separate PDF page, and saving the PDF.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates barcode images, builds a PDF,
    /// and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare output directory and PDF file path
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "ITF_PdfDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);
        string pdfPath = Path.Combine(outputDir, "ITF_Barcodes.pdf");

        // --------------------------------------------------------------------
        // Define the set of border styles to apply (limited to 4 in evaluation mode)
        // --------------------------------------------------------------------
        var borderStyles = new ITF14BorderType[]
        {
            ITF14BorderType.None,
            ITF14BorderType.Frame,
            ITF14BorderType.Bar,
            ITF14BorderType.FrameOut
        };

        // --------------------------------------------------------------------
        // Generate barcode images for each border style and store them in memory
        // --------------------------------------------------------------------
        var barcodeBytes = new List<byte[]>();

        for (int i = 0; i < Math.Min(4, borderStyles.Length); i++)
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
            {
                // Set barcode visual parameters
                generator.Parameters.Barcode.XDimension.Pixels = 2;
                generator.Parameters.Barcode.ITF.BorderType = borderStyles[i];

                // Save barcode as PNG into a memory stream
                using (var ms = new MemoryStream())
                {
                    generator.Save(ms, BarCodeImageFormat.Png);
                    barcodeBytes.Add(ms.ToArray());
                }
            }
        }

        // --------------------------------------------------------------------
        // Create a PDF document and embed each barcode image on its own page
        // --------------------------------------------------------------------
        var imageStreams = new List<MemoryStream>();
        using (var pdfDoc = new Document())
        {
            foreach (var bytes in barcodeBytes)
            {
                var imgStream = new MemoryStream(bytes);
                imageStreams.Add(imgStream);

                // Add a new page for the current barcode
                var page = pdfDoc.Pages.Add();

                // Configure the PDF image object
                var pdfImage = new Aspose.Pdf.Image
                {
                    ImageStream = imgStream,
                    FixWidth = 200,
                    FixHeight = 100,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new MarginInfo { Top = 20 }
                };

                // Add the image to the page's paragraph collection
                page.Paragraphs.Add(pdfImage);
            }

            // Save the assembled PDF to disk
            pdfDoc.Save(pdfPath);
        }

        // --------------------------------------------------------------------
        // Clean up memory streams used for the images
        // --------------------------------------------------------------------
        foreach (var ms in imageStreams)
        {
            ms.Dispose();
        }

        // --------------------------------------------------------------------
        // Inform the user where the PDF was saved
        // --------------------------------------------------------------------
        Console.WriteLine("PDF with ITF barcodes saved to:");
        Console.WriteLine(pdfPath);
    }
}