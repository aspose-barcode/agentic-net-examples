// Title: Measure memory usage while recognizing barcodes in a multi‑page PDF
// Description: Demonstrates loading a PDF, converting each page to an image, recognizing all supported barcodes, and measuring the memory consumed per page.
// Category-Description: This example belongs to the Aspose.BarCode barcode‑recognition category. It shows how to use Aspose.Pdf to render PDF pages, Aspose.BarCode.BarCodeRecognition to detect barcodes, and .NET memory‑profiling APIs to assess resource usage. Typical scenarios include batch processing of large documents, performance tuning, and ensuring scalability of barcode‑scanning solutions.
// Prompt: Measure memory consumption while recognizing barcodes in a large multi‑page PDF document.
// Tags: barcode, recognition, memory, pdf, aspose.barcode, aspose.pdf, c#, console

using System;
using System.IO;
using System.Diagnostics;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;

/// <summary>
/// Example program that converts each page of a PDF to an image, reads all supported barcodes,
/// and reports the memory used for the recognition of each page.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional PDF file path argument; otherwise uses "sample.pdf".
    /// </summary>
    /// <param name="args">Command‑line arguments.</param>
    static void Main(string[] args)
    {
        // Determine PDF file path (first argument or default)
        string pdfPath = args.Length > 0 ? args[0] : "sample.pdf";

        // Verify that the PDF file exists before proceeding
        if (!File.Exists(pdfPath))
        {
            Console.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Open the PDF document using Aspose.Pdf
        using (Document pdfDoc = new Document(pdfPath))
        {
            // Set up a PDF converter to render pages as images
            PdfConverter pdfConverter = new PdfConverter(pdfDoc);
            pdfConverter.RenderingOptions.BarcodeOptimization = true; // Optimize rendering for barcode detection
            pdfConverter.Resolution = new Resolution(300);            // High‑resolution rendering
            pdfConverter.StartPage = 1;
            pdfConverter.EndPage = pdfDoc.Pages.Count;

            // Perform the conversion; images will be retrieved one by one
            pdfConverter.DoConvert();

            int pageNumber = 1;
            // Iterate through all rendered page images
            while (pdfConverter.HasNextImage())
            {
                using (MemoryStream pageStream = new MemoryStream())
                {
                    // Render the current page into the memory stream (default image format)
                    pdfConverter.GetNextImage(pageStream);
                    pageStream.Position = 0; // Reset stream position for reading

                    // Capture memory usage before barcode recognition
                    long memoryBefore = GC.GetTotalMemory(true);

                    // Recognize all supported barcode types on the page image
                    using (BarCodeReader reader = new BarCodeReader(pageStream, DecodeType.AllSupportedTypes))
                    {
                        foreach (var result in reader.ReadBarCodes())
                        {
                            Console.WriteLine($"Page {pageNumber}: Type={result.CodeTypeName}, Text={result.CodeText}");
                        }
                    }

                    // Capture memory usage after recognition and report the delta
                    long memoryAfter = GC.GetTotalMemory(true);
                    Console.WriteLine($"Memory used for page {pageNumber}: {memoryAfter - memoryBefore} bytes");
                }

                pageNumber++;
            }

            // Clean up the converter resources
            pdfConverter.Close();
        }
    }
}