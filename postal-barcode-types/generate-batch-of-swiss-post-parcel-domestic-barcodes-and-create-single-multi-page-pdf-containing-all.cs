// Title: Generate Swiss Post Parcel Domestic Barcodes and Combine into Multi‑Page PDF
// Description: Demonstrates creating Swiss Post Parcel domestic barcodes with Aspose.BarCode and embedding them into a single multi‑page PDF using Aspose.Pdf.
// Category-Description: This example belongs to the barcode generation and PDF composition category of Aspose.BarCode. It showcases the use of BarcodeGenerator (EncodeTypes.SwissPostParcel), configuring barcode appearance, exporting to PNG, and then inserting each image into a PDF document (Document, Image). Typical scenarios include batch barcode creation for shipping labels, reports, or archival PDFs where each barcode occupies its own page.
// Prompt: Generate a batch of Swiss Post Parcel domestic barcodes and create a single multi‑page PDF containing all.
// Tags: swisspost, parcel, barcode, generation, pdf, multipage, aspose.barcode, aspose.pdf

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Pdf;

/// <summary>
/// Example program that generates Swiss Post Parcel domestic barcodes and compiles them into a multi‑page PDF.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates up to four barcode images, adds each to a PDF page, saves the PDF, and writes the output path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        try
        {
            // Define sample domestic Swiss Post Parcel identifiers (original format with dots).
            var codes = new List<string>
            {
                "98.34.123456.12345678",
                "99.12.654321.87654321",
                "98.56.111111.22222222"
            };

            // Limit the number of barcodes/pages to 4 (evaluation mode restriction).
            int count = Math.Min(codes.Count, 4);
            var streams = new List<MemoryStream>();

            // Generate a PNG image for each barcode and store it in a memory stream.
            for (int i = 0; i < count; i++)
            {
                using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, codes[i]))
                {
                    // Adjust visual parameters: module size and bar height.
                    generator.Parameters.Barcode.XDimension.Pixels = 2f;
                    generator.Parameters.Barcode.BarHeight.Pixels = 40f;

                    var ms = new MemoryStream();
                    generator.Save(ms, BarCodeImageFormat.Png);
                    ms.Position = 0; // Reset stream position for later reading.
                    streams.Add(ms);
                }
            }

            // Determine output PDF file path in the temporary folder.
            string outputPath = Path.Combine(Path.GetTempPath(), "SwissPostDomesticBarcodes.pdf");

            // Create a PDF document and add one page per barcode image.
            using (var pdfDoc = new Document())
            {
                for (int i = 0; i < streams.Count; i++)
                {
                    // Add a new page to the PDF.
                    var page = pdfDoc.Pages.Add();

                    // Create an Image object that references the barcode stream.
                    var img = new Image
                    {
                        ImageStream = streams[i],
                        FixWidth = 200.0,
                        FixHeight = 100.0,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        Margin = new MarginInfo { Top = 20 }
                    };

                    // Insert the image into the page's paragraph collection.
                    page.Paragraphs.Add(img);
                }

                // Save the assembled PDF to the specified location.
                pdfDoc.Save(outputPath);
            }

            // Release all memory streams now that the PDF has been saved.
            foreach (var ms in streams)
            {
                ms.Dispose();
            }

            // Inform the user where the PDF was created.
            Console.WriteLine($"PDF with {count} Swiss Post Parcel domestic barcodes created at:");
            Console.WriteLine(outputPath);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}