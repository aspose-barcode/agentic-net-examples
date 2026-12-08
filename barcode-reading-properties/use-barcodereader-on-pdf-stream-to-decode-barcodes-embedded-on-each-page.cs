// Title: Decode barcodes from each page of a PDF using BarCodeReader
// Description: Demonstrates how to render PDF pages to images in memory and use Aspose.BarCode's BarCodeReader to extract all supported barcode types from each page.
// Category-Description: This example belongs to the Aspose.BarCode for .NET barcode recognition category, illustrating the use of BarCodeReader together with Aspose.Pdf rendering classes (PdfConverter, Document). Typical scenarios include scanning PDFs for embedded barcodes, batch processing of multi‑page documents, and extracting data without writing temporary image files. Developers often need to combine PDF rendering with barcode decoding to automate data capture workflows.
// Prompt: Use BarCodeReader on a PDF stream to decode barcodes embedded on each page.
// Tags: barcode recognition, pdf processing, decode, all symbologies, aspnet, aspose.barcode, aspose.pdf, in‑memory stream

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that reads a PDF file, renders each page to an in‑memory image,
/// and decodes any barcodes present using Aspose.BarCode's <see cref="BarCodeReader"/>.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the PDF, converts pages to images, and prints detected barcode types and values.
    /// </summary>
    static void Main()
    {
        // Path to the source PDF file
        string pdfPath = "sample.pdf";

        // Verify that the PDF file exists before proceeding
        if (!File.Exists(pdfPath))
        {
            Console.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF document
        using (var pdfDoc = new Document(pdfPath))
        {
            // Initialize a PdfConverter to render pages as images
            var pdfConverter = new PdfConverter(pdfDoc);
            pdfConverter.RenderingOptions.BarcodeOptimization = true; // Enable barcode‑friendly rendering
            pdfConverter.Resolution = new Resolution(300); // Set image resolution (dpi)
            pdfConverter.StartPage = 1; // Start from the first page
            pdfConverter.EndPage = pdfDoc.Pages.Count; // Process all pages

            // Perform the conversion; images will be retrieved later via GetNextImage
            pdfConverter.DoConvert();

            int pageNumber = 1; // Track the current page number for output

            // Iterate through each rendered page image
            while (pdfConverter.HasNextImage())
            {
                using (var ms = new MemoryStream())
                {
                    // Render the current page into the memory stream (default image format)
                    pdfConverter.GetNextImage(ms);
                    ms.Position = 0; // Reset stream position for reading

                    // Create a BarCodeReader to decode all supported barcode types from the image stream
                    using (var reader = new BarCodeReader(ms, DecodeType.AllSupportedTypes))
                    {
                        var results = reader.ReadBarCodes();

                        // Output each detected barcode's type and text
                        foreach (var result in results)
                        {
                            Console.WriteLine($"Page {pageNumber}: Type={result.CodeTypeName}, Text={result.CodeText}");
                        }
                    }
                }

                pageNumber++; // Move to the next page number
            }

            // Clean up the converter resources
            pdfConverter.Close();
        }
    }
}