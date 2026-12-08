// Title: Generate HIBC LIC Barcode and Embed in PDF
// Description: Demonstrates creating a HIBC LIC barcode with primary data using Aspose.BarCode, converting it to PNG, and embedding the image into a PDF document with Aspose.Pdf.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It shows how to use the ComplexBarcodeGenerator together with HIBCLICPrimaryDataCodetext to produce a HIBC LIC (License Information Code) barcode, then embed the resulting image into a PDF using Aspose.Pdf's Document and Image classes. Developers working with healthcare or logistics labeling often need to generate HIBC barcodes and combine them with PDF reports or forms, making this pattern a common requirement.
// Prompt: Generate a HIBC LIC barcode with primary data and embed it into a PDF document.
// Tags: hibc, lic, barcode, pdf, aspose.barcode, aspose.pdf, complexbarcode, generation, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Pdf;

/// <summary>
/// Example program that creates a HIBC LIC barcode with primary data,
/// saves it as a PNG image in memory, and embeds the image into a PDF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, embeds it in a PDF,
    /// and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDir);
        string pdfPath = Path.Combine(outputDir, "HIBCLICPrimary.pdf");

        // Configure primary data for the HIBC LIC barcode
        HIBCLICPrimaryDataCodetext primaryCodetext = new HIBCLICPrimaryDataCodetext
        {
            BarcodeType = EncodeTypes.HIBCQRLIC,
            Data = new PrimaryData
            {
                ProductOrCatalogNumber = "12345",
                LabelerIdentificationCode = "A999",
                UnitOfMeasureID = 1
            }
        };

        // Generate the barcode image into a memory stream
        using (MemoryStream barcodeStream = new MemoryStream())
        {
            using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(primaryCodetext))
            {
                // Set X-dimension (module width) to 10 pixels for better readability
                generator.Parameters.Barcode.XDimension.Pixels = 10;
                generator.Save(barcodeStream, BarCodeImageFormat.Png);
            }

            // Reset stream position before reading it for PDF embedding
            barcodeStream.Position = 0;

            // Create a new PDF document and add a page
            using (Document pdfDoc = new Document())
            {
                var page = pdfDoc.Pages.Add();

                // Create an image object that reads from the barcode stream
                var pdfImage = new Aspose.Pdf.Image
                {
                    ImageStream = barcodeStream,
                    FixWidth = 200,
                    FixHeight = 200,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };

                // Add the image to the page's paragraph collection
                page.Paragraphs.Add(pdfImage);

                // Save the PDF to the specified path
                pdfDoc.Save(pdfPath);
            }
        }

        // Inform the user where the PDF was saved
        Console.WriteLine($"PDF with HIBC LIC barcode saved to: {pdfPath}");
    }
}