// Title: Generate Codabar barcode and embed in PDF
// Description: Demonstrates creating a Codabar barcode with specific start/stop symbols and inserting it into a PDF document.
// Category-Description: This example belongs to the Aspose.BarCode for .NET barcode generation category, showing how to configure Codabar parameters, render the barcode as an image, and embed it into a PDF using Aspose.Pdf. Developers often need to produce printable reports or invoices that include machine‑readable barcodes; the key classes used are BarcodeGenerator, BarCodeImageFormat, and Aspose.Pdf.Document. The snippet illustrates typical steps for barcode creation, image handling via streams, and PDF composition.
// Prompt: Generate a Codabar barcode with start symbol A, stop symbol B, and embed it in a PDF report.
// Tags: codabar, barcode, pdf, aspose.barcode, aspose.pdf, image, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Pdf;

/// <summary>
/// Example program that creates a Codabar barcode with start symbol A and stop symbol B,
/// then embeds the generated barcode image into a PDF report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output PDF file path in the current working directory.
        string outputPdf = Path.Combine(Directory.GetCurrentDirectory(), "CodabarReport.pdf");

        // Initialize the barcode generator for Codabar with the data "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "123456"))
        {
            // Set the start and stop symbols as required by the prompt.
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.A;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.B;

            // Adjust the X-dimension (module width) for better visual quality.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Render the barcode to a memory stream in PNG format.
            using (var barcodeStream = new MemoryStream())
            {
                generator.Save(barcodeStream, BarCodeImageFormat.Png);
                // Reset stream position to the beginning before reading.
                barcodeStream.Position = 0;

                // Create a new PDF document and add a page.
                using (var pdfDoc = new Document())
                {
                    var page = pdfDoc.Pages.Add();

                    // Create an Aspose.Pdf.Image from the barcode stream.
                    var pdfImage = new Aspose.Pdf.Image { ImageStream = barcodeStream };

                    // Add the image to the page's paragraph collection.
                    page.Paragraphs.Add(pdfImage);

                    // Save the PDF document to the specified file.
                    pdfDoc.Save(outputPdf);
                }
            }
        }

        // Inform the user that the PDF report has been generated.
        Console.WriteLine($"PDF report generated: {outputPdf}");
    }
}