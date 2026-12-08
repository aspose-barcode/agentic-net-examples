// Title: Batch PDF Image Extraction and Multithreaded Barcode Decoding
// Description: Demonstrates how to extract each page of a PDF as an image and decode any barcodes present using Aspose.BarCode with multithreading enabled.
// Category-Description: This example belongs to the Aspose.BarCode for .NET PDF processing and barcode recognition category. It shows how to combine Aspose.Pdf (Document, PdfConverter) with Aspose.BarCode (BarCodeReader) to read barcodes from rendered PDF images. Typical use cases include automated invoice processing, document archiving, and bulk scanning where multiple CPU cores are leveraged for faster barcode detection. Developers often need to render PDF pages to images, configure barcode reader settings, and iterate over results.
// Prompt: Develop a batch job that extracts images from PDF files and decodes barcodes with multithreading enabled.
// Tags: pdf, image extraction, barcode decoding, multithreading, aspose.barcode, aspose.pdf, all-supported-types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates batch extraction of images from a PDF and multithreaded barcode decoding using Aspose libraries.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Processes the specified PDF, renders each page to an image, and reads any barcodes found.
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

        // Enable multithreading for barcode recognition to utilize all CPU cores
        BarCodeReader.ProcessorSettings.UseAllCores = true;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = Environment.ProcessorCount;

        // Load the PDF document
        using (var pdfDoc = new Document(pdfPath))
        {
            // Initialize a PDF converter to render pages as images
            using (var pdfConverter = new PdfConverter(pdfDoc))
            {
                // Optimize rendering for barcode detection and set resolution
                pdfConverter.RenderingOptions.BarcodeOptimization = true;
                pdfConverter.Resolution = new Resolution(300);

                int pageCount = pdfDoc.Pages.Count;

                // Iterate through each page in the PDF
                for (int page = 1; page <= pageCount; page++)
                {
                    // Configure the converter to process a single page
                    pdfConverter.StartPage = page;
                    pdfConverter.EndPage = page;
                    pdfConverter.DoConvert();

                    // Retrieve all rendered images for the current page
                    while (pdfConverter.HasNextImage())
                    {
                        using (var imageStream = new MemoryStream())
                        {
                            // Render the current page image into the memory stream (default format is JPEG)
                            pdfConverter.GetNextImage(imageStream);
                            imageStream.Position = 0;

                            // Initialize the barcode reader for the image stream, supporting all barcode types
                            using (var reader = new BarCodeReader(imageStream, DecodeType.AllSupportedTypes))
                            {
                                // Read and output each detected barcode
                                foreach (var result in reader.ReadBarCodes())
                                {
                                    Console.WriteLine($"Page {page}: Type={result.CodeTypeName}, Text={result.CodeText}");
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}