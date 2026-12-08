// Title: Read barcodes from each PDF page by converting pages to images
// Description: Demonstrates extracting each page of a PDF as an image and using Aspose.BarCode's BarCodeReader to detect all supported barcode types.
// Category-Description: This example belongs to the Aspose.BarCode for .NET PDF barcode extraction category. It shows how to combine Aspose.Pdf (Document, PdfConverter) with Aspose.BarCode (BarCodeReader, DecodeType) to read barcodes from scanned or generated PDFs. Typical use cases include processing invoices, shipping documents, or any PDF containing barcodes where developers need to programmatically retrieve barcode data.
// Prompt: Read barcodes from PDF pages by extracting each page as an image and feeding it to BarCodeReader.
// Tags: pdf, barcode, extraction, image conversion, aspnet, aspose.pdf, aspose.barcode, decode, all-supported-types

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading barcodes from each page of a PDF by converting pages to images and scanning them with BarCodeReader.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional PDF file path argument, converts each page to an image, and prints detected barcode types and values.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument may be the PDF file path.</param>
    static void Main(string[] args)
    {
        // Determine PDF file path: use first argument if provided, otherwise default to "sample.pdf"
        string pdfPath = args.Length > 0 ? args[0] : "sample.pdf";

        // Verify that the PDF file exists before proceeding
        if (!File.Exists(pdfPath))
        {
            Console.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF document
        using (Document pdfDoc = new Document(pdfPath))
        {
            // Initialize a PdfConverter to render PDF pages as images
            PdfConverter pdfConverter = new PdfConverter(pdfDoc);
            pdfConverter.RenderingOptions.BarcodeOptimization = true; // Enable barcode optimization for better detection
            pdfConverter.Resolution = new Resolution(300); // Set image resolution (DPI)
            pdfConverter.StartPage = 1; // Start from the first page
            pdfConverter.EndPage = pdfDoc.Pages.Count; // Process all pages
            pdfConverter.DoConvert(); // Begin conversion process

            int pageNumber = 1; // Track current page number for output

            // Iterate through each generated image
            while (pdfConverter.HasNextImage())
            {
                using (MemoryStream imageStream = new MemoryStream())
                {
                    // Render the next page to the memory stream (defaults to JPEG format)
                    pdfConverter.GetNextImage(imageStream);
                    imageStream.Position = 0; // Reset stream position for reading

                    // Create a BarCodeReader to scan the image for all supported barcode types
                    using (BarCodeReader reader = new BarCodeReader(imageStream, DecodeType.AllSupportedTypes))
                    {
                        // Enumerate all detected barcodes on the current page
                        foreach (var result in reader.ReadBarCodes())
                        {
                            Console.WriteLine($"Page {pageNumber}: Type={result.CodeTypeName}, Text={result.CodeText}");
                        }
                    }
                }

                pageNumber++; // Move to the next page number
            }
        }
    }
}