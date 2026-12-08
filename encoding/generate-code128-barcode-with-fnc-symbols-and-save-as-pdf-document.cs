// Title: Generate Code128 Barcode with FNC Symbols and Save as PDF
// Description: Demonstrates creating a Code128 barcode that includes FNC1‑FNC3 control characters and embedding the barcode image into a PDF file using Aspose.BarCode and Aspose.Pdf.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on advanced symbology features such as function (FNC) symbols. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to produce a barcode image, and Aspose.Pdf's Document, Page, and Image classes to embed that image into a PDF document. Developers working with barcode creation, customization, and PDF integration will find this pattern useful for generating printable assets in automated workflows.
// Prompt: Generate a Code128 barcode with FNC symbols and save as PDF document.
// Tags: code128, fnc, barcode, pdf, aspose.barcode, aspose.pdf, generation, image, embed

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Pdf;

/// <summary>
/// Example program that creates a Code128 barcode containing FNC symbols,
/// converts it to a PNG image, and embeds the image into a PDF document.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode, embeds it in a PDF,
    /// and saves the resulting file to the current directory.
    /// </summary>
    static void Main()
    {
        // Define the output PDF file path in the current working directory.
        string outputPdfPath = Path.Combine(Directory.GetCurrentDirectory(), "Code128FNC.pdf");

        // Build the barcode text: "Aspose" followed by FNC1, FNC2, and FNC3 characters (ASCII 200‑202).
        string codeText = "Aspose" + ((char)200).ToString() + ((char)201).ToString() + ((char)202).ToString();

        // Initialize the barcode generator for Code128 with the prepared text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Optional: adjust the module (X) dimension to control barcode size (2 pixels per module).
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Create a memory stream to hold the generated PNG image.
            using (var barcodeStream = new MemoryStream())
            {
                // Save the barcode image to the stream in PNG format.
                generator.Save(barcodeStream, BarCodeImageFormat.Png);
                // Reset stream position to the beginning for reading.
                barcodeStream.Position = 0;

                // Create a new PDF document.
                using (var pdfDoc = new Document())
                {
                    // Add a new page to the PDF.
                    var page = pdfDoc.Pages.Add();

                    // Create an Aspose.Pdf.Image object that reads from the barcode stream.
                    var pdfImage = new Aspose.Pdf.Image
                    {
                        ImageStream = barcodeStream,
                        FixWidth = 200,   // Set desired image width.
                        FixHeight = 100,  // Set desired image height.
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    };

                    // Add the image to the page's paragraph collection.
                    page.Paragraphs.Add(pdfImage);

                    // Save the PDF document to the specified file path.
                    pdfDoc.Save(outputPdfPath);
                }
            }
        }

        // Inform the user where the PDF was saved.
        Console.WriteLine($"PDF saved to: {outputPdfPath}");
    }
}