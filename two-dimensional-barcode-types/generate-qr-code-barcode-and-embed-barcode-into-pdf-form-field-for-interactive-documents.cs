// Title: Generate QR Code and embed into PDF form field
// Description: Demonstrates creating a QR Code barcode with Aspose.BarCode, converting it to an image, and embedding it into a button field of a PDF document using Aspose.Pdf for interactive forms.
// Category-Description: This example belongs to the Aspose.BarCode for .NET barcode generation and Aspose.Pdf form manipulation category. It shows how to use BarcodeGenerator (EncodeTypes.QR) to produce a QR Code, customize colors and error correction, and then insert the generated image into a PDF button field via Aspose.Pdf's Form API. Developers creating interactive PDFs, such as fillable forms or documents with clickable barcode elements, can follow this pattern to integrate barcodes seamlessly.
// Prompt: Generate QR Code barcode and embed barcode into PDF form field for interactive documents.
// Tags: qr code, barcode generation, pdf form, interactive document, aspose.barcode, aspose.pdf, embed image, button field

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

/// <summary>
/// Demonstrates generating a QR Code barcode and embedding it into a PDF button form field.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates QR Code, embeds into PDF, and saves the file.
    /// </summary>
    static void Main()
    {
        // Output PDF file path
        string outputPdfPath = "QrBarcodeForm.pdf";

        // Text to encode in the QR Code
        string qrText = "https://example.com";

        try
        {
            // Create a QR Code generator with specified text
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, qrText))
            {
                // Set barcode and background colors
                generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
                generator.Parameters.BackColor = Aspose.Drawing.Color.White;

                // Set QR Code error correction level
                generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

                // Save the generated barcode to a memory stream as PNG
                using (var barcodeStream = new MemoryStream())
                {
                    generator.Save(barcodeStream, BarCodeImageFormat.Png);
                    barcodeStream.Position = 0; // Reset stream position for reading

                    // Create a new PDF document
                    using (var pdfDoc = new Document())
                    {
                        // Add a page to the PDF
                        var page = pdfDoc.Pages.Add();

                        // Define rectangle for the button field (lower-left X, lower-left Y, upper-right X, upper-right Y)
                        var rect = new Rectangle(100, 500, 300, 700);
                        var buttonField = new ButtonField(page, rect);

                        // Create a PDF image from the barcode stream and add it to the button field
                        using (var pdfImage = new Aspose.Pdf.Drawing.PdfImage(barcodeStream))
                        {
                            buttonField.AddImage(pdfImage);
                        }

                        // Add the button field to the PDF form on page 1
                        pdfDoc.Form.Add(buttonField, 1);

                        // Save the PDF document to the specified path
                        pdfDoc.Save(outputPdfPath);
                    }
                }
            }

            // Inform the user where the PDF was saved
            Console.WriteLine("PDF with embedded QR Code saved to: " + Path.GetFullPath(outputPdfPath));
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}