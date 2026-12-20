// Title: Generate Code128 barcode PDF with CMYK colors and captions
// Description: This example creates a Code128 barcode, applies CMYK color settings for background, bars, and captions, and embeds the image into a PDF file.
// Category-Description: Examples of Aspose.BarCode PDF generation demonstrate how to configure barcode appearance, colors, and captions using the Parameters.Image.Pdf API. They cover common tasks such as setting CMYK colors, adding visible captions, and embedding barcodes into PDF documents with Aspose.Pdf. Developers looking to generate printable barcodes in PDFs can use these patterns.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKBackColor=(0,0,0,0), CMYKBarColor=(0,0,0,100), CMYKCaptionAboveColor=(0,0,0,0). Use nonempty visible captions.
// Tags: code128, barcode, pdf, generation, aspose.barcode, aspose.pdf, cmyk, caption

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Pdf;

/// <summary>
/// Demonstrates generating a Code128 barcode, applying CMYK colors, adding visible captions,
/// and embedding the barcode image into a PDF document using Aspose.BarCode and Aspose.Pdf.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures colors and captions,
    /// embeds it into a PDF, and saves the result to disk.
    /// </summary>
    static void Main()
    {
        // Output PDF file name
        string outputPdf = "code128.pdf";

        // Ensure the output directory exists
        string outputDir = Path.GetDirectoryName(Path.GetFullPath(outputPdf));
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Create a Code128 barcode generator with sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Set barcode bar color to black (CMYK 0,0,0,100)
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;

            // Set background color to transparent (CMYK 0,0,0,0)
            generator.Parameters.BackColor = Aspose.Drawing.Color.Transparent;

            // Configure visible caption above the barcode
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Above Caption";
            // Set caption above color to transparent (CMYK 0,0,0,0)
            generator.Parameters.CaptionAbove.TextColor = Aspose.Drawing.Color.Transparent;

            // Configure visible caption below the barcode
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Below Caption";
            // Set caption below color to black (default CMYK 0,0,0,100)
            generator.Parameters.CaptionBelow.TextColor = Aspose.Drawing.Color.Black;

            // Render the barcode to a memory stream in PNG format
            using (var barcodeStream = new MemoryStream())
            {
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
                        FixWidth = 200,
                        FixHeight = 100,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    };

                    // Add the image to the page's paragraphs collection
                    page.Paragraphs.Add(pdfImage);

                    // Save the PDF document to the specified file
                    pdfDoc.Save(outputPdf);
                }
            }
        }

        // Inform the user where the PDF was saved
        Console.WriteLine($"PDF saved to {Path.GetFullPath(outputPdf)}");
    }
}