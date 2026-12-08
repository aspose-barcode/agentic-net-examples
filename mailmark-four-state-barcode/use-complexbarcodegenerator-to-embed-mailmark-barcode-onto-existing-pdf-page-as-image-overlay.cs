// Title: Embed Mailmark Barcode onto PDF using ComplexBarcodeGenerator
// Description: Demonstrates generating a Mailmark 2D barcode with Aspose.BarCode and overlaying it onto a new PDF page as an image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It shows how to use ComplexBarcodeGenerator together with Aspose.Pdf to create a Mailmark barcode, customize its appearance, and embed it as an image overlay on a PDF document. Developers working with postal barcodes, document automation, or PDF report generation often need to combine barcode creation with PDF manipulation, leveraging classes such as ComplexBarcodeGenerator, Mailmark2DCodetext, Document, and Image.
/// Prompt: Use ComplexBarcodeGenerator to embed a Mailmark barcode onto an existing PDF page as an image overlay.
/// Tags: mailmark, barcode, pdf, image overlay, complexbarcode, aspose.barcode, aspose.pdf

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Pdf;

/// <summary>
/// Generates a Mailmark 2D barcode and embeds it into a PDF document as an image overlay.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output folder, generates the barcode, adds it to a PDF page, and saves the result.
    /// </summary>
    static void Main()
    {
        // Prepare output directory and file path
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }
        string pdfPath = Path.Combine(outputDir, "MailmarkOnPdf.pdf");

        // Define Mailmark 2D barcode data
        var mailmark = new Mailmark2DCodetext
        {
            UPUCountryID = "JGB ",
            InformationTypeID = "0",
            VersionID = "1",
            Class = "1",
            SupplyChainID = 123,
            ItemID = 1234,
            DestinationPostCodeAndDPS = "EF61AH8T ",
            RTSFlag = "0",
            ReturnToSenderPostCode = " QWE2 ",
            CustomerContent = "CUST01",
            DataMatrixType = Mailmark2DType.Type_7
        };

        // Generate barcode image into a memory stream
        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Adjust barcode visual parameters
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;

            using (var barcodeStream = new MemoryStream())
            {
                // Save barcode as PNG to the stream
                generator.Save(barcodeStream, BarCodeImageFormat.Png);
                barcodeStream.Position = 0; // Reset stream position for reading

                // Create a new PDF document and add a page
                using (var pdfDoc = new Document())
                {
                    var page = pdfDoc.Pages.Add();

                    // Create an image object from the barcode stream
                    var pdfImage = new Aspose.Pdf.Image
                    {
                        ImageStream = barcodeStream,
                        FixWidth = 200.0,
                        FixHeight = 200.0,
                        HorizontalAlignment = Aspose.Pdf.HorizontalAlignment.Center,
                        VerticalAlignment = Aspose.Pdf.VerticalAlignment.Center
                    };

                    // Add the image to the page's paragraph collection
                    page.Paragraphs.Add(pdfImage);

                    // Save the PDF file
                    pdfDoc.Save(pdfPath);
                }
            }
        }

        Console.WriteLine($"PDF with Mailmark barcode saved to: {pdfPath}");
    }
}