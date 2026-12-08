// Title: Generate Han Xin Barcode and Export to PDF
// Description: Demonstrates creating a Han Xin barcode with automatic encoding mode and embedding it into a PDF file using Aspose.BarCode and Aspose.Pdf.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and export category. It showcases the use of BarcodeGenerator, EncodeTypes, and HanXinEncodeMode to produce a Han Xin symbology barcode, then utilizes Aspose.Pdf's Document and Image classes to embed the generated image into a native PDF. Developers working with barcode creation, encoding configuration, and PDF output will find this pattern useful for automating document generation workflows.
// Prompt: Generate a Han Xin barcode with EncodeMode set to Auto and export the generated image to native PDF format.
// Tags: hanxin, barcode, generation, pdf, aspose.barcode, aspose.pdf, encode-mode, auto, image, export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Pdf;

/// <summary>
/// Example program that creates a Han Xin barcode, sets its encoding mode to Auto,
/// and saves the barcode image inside a PDF document.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output PDF file name.
        string outputPdf = "HanXinBarcode.pdf";

        // Text to encode in the barcode.
        string codeText = "Sample123";

        // Create a barcode generator for Han Xin symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, codeText))
        {
            // Set the Han Xin encoding mode to automatic selection.
            generator.Parameters.Barcode.HanXin.EncodeMode = HanXinEncodeMode.Auto;

            // Render the barcode to a memory stream in PNG format.
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                ms.Position = 0; // Reset stream position for reading.

                // Create a new PDF document.
                using (var pdfDoc = new Document())
                {
                    // Add a page to the PDF.
                    var page = pdfDoc.Pages.Add();

                    // Create an image object from the barcode stream.
                    var pdfImage = new Aspose.Pdf.Image
                    {
                        ImageStream = ms,
                        FixWidth = 300,
                        FixHeight = 300,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    };

                    // Add the image to the page's paragraphs collection.
                    page.Paragraphs.Add(pdfImage);

                    // Save the PDF to the specified file.
                    pdfDoc.Save(outputPdf);
                }
            }
        }

        // Inform the user where the PDF was saved.
        Console.WriteLine("PDF saved to " + Path.GetFullPath(outputPdf));
    }
}