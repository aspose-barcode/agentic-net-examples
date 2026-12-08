// Title: Create PDF417 barcode and embed in PDF
// Description: Generates a PDF417 barcode from a string, embeds it into a PDF document, and saves the result.
// Category-Description: This example belongs to the Aspose.BarCode generation and Aspose.Pdf integration category. It demonstrates using BarcodeGenerator (Aspose.BarCode.Generation) to create a PDF417 barcode image, then embedding that image into a PDF using Aspose.Pdf.Document. Typical use cases include adding machine‑readable data to reports, tickets, or forms. Developers often need to combine barcode creation with PDF output, leveraging these key API classes for seamless document generation.
// Prompt: Create a PDF417 barcode with data "SamplePDF417Data" and save as PDF.
// Tags: pdf417, barcode, generation, pdf, aspose.barcode, aspose.pdf

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Pdf;
using Aspose.Pdf.Text;

/// <summary>
/// Demonstrates generating a PDF417 barcode and embedding it into a PDF file using Aspose.BarCode and Aspose.Pdf.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, adds it to a PDF, and saves the file.
    /// </summary>
    static void Main()
    {
        const string codeText = "SamplePDF417Data";
        const string outputPdfPath = "Pdf417Barcode.pdf";

        // Generate PDF417 barcode as a PNG image stored in a memory stream.
        using (var barcodeStream = new MemoryStream())
        {
            // Configure and generate the barcode.
            using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, codeText))
            {
                generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
                generator.Parameters.BackColor = Aspose.Drawing.Color.White;
                generator.Parameters.Barcode.XDimension.Pixels = 2f;
                generator.Save(barcodeStream, BarCodeImageFormat.Png);
            }

            // Reset stream position to the beginning before reading.
            barcodeStream.Position = 0;

            // Create a new PDF document and embed the barcode image.
            using (var pdfDoc = new Document())
            {
                // Add a page to the PDF.
                var page = pdfDoc.Pages.Add();

                // Prepare the image object with sizing and alignment.
                var pdfImage = new Aspose.Pdf.Image
                {
                    ImageStream = barcodeStream,
                    FixWidth = 300.0,
                    FixHeight = 150.0,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };

                // Add the image to the page's paragraph collection.
                page.Paragraphs.Add(pdfImage);

                // Save the PDF to the specified file path.
                pdfDoc.Save(outputPdfPath);
            }
        }

        Console.WriteLine($"PDF417 barcode saved to '{outputPdfPath}'.");
    }
}