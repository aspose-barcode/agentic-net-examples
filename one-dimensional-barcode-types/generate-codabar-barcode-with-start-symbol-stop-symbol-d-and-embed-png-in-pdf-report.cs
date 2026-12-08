// Title: Generate Codabar barcode and embed in PDF
// Description: Demonstrates creating a Codabar barcode with start symbol A and stop symbol D, saving it as PNG, and inserting the image into a PDF report.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showing how to configure Codabar parameters, render the barcode to an image, and combine it with Aspose.Pdf to produce a document. Developers working with barcode creation for reports, invoices, or labels often need to generate barcodes programmatically and embed them into PDF files using the BarcodeGenerator, BarCodeImageFormat, and Document classes.
// Prompt: Generate a Codabar barcode with start symbol A, stop symbol D, and embed the PNG in a PDF report.
// Tags: codabar, barcode generation, pdf embedding, aspose.barcode, aspose.pdf, png, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Pdf;

/// <summary>
/// Example program that creates a Codabar barcode, saves it as a PNG image,
/// and embeds the image into a PDF document.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define output directory and file paths
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);
        string barcodePath = Path.Combine(outputDir, "codabar.png");
        string pdfPath = Path.Combine(outputDir, "report.pdf");

        // Use a memory stream to hold the generated barcode image
        using (var barcodeStream = new MemoryStream())
        {
            // Generate Codabar barcode with specific start/stop symbols
            using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "12345"))
            {
                generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.A;
                generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.D;
                generator.Parameters.Barcode.XDimension.Pixels = 2f; // Set module width
                generator.Save(barcodeStream, BarCodeImageFormat.Png);
            }

            // Reset stream position for subsequent reads
            barcodeStream.Position = 0;

            // Optional: Save the PNG file to disk
            using (var fileStream = File.Create(barcodePath))
            {
                barcodeStream.CopyTo(fileStream);
            }

            // Reset stream again before using it for PDF embedding
            barcodeStream.Position = 0;

            // Create a new PDF document and add the barcode image
            using (var pdfDoc = new Document())
            {
                var page = pdfDoc.Pages.Add();
                var pdfImage = new Image
                {
                    ImageStream = barcodeStream,
                    FixWidth = 200.0,
                    FixHeight = 100.0,
                    HorizontalAlignment = HorizontalAlignment.Center
                };
                page.Paragraphs.Add(pdfImage);
                pdfDoc.Save(pdfPath);
            }
        }

        // Inform the user where the files were saved
        Console.WriteLine($"Barcode image saved to: {barcodePath}");
        Console.WriteLine($"PDF report saved to: {pdfPath}");
    }
}