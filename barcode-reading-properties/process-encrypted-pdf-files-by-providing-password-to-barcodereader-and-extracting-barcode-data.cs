// Title: Extract barcodes from encrypted PDF using Aspose.BarCode
// Description: Demonstrates how to open a password‑protected PDF with Aspose.Pdf, render each page to an image, and read all supported barcodes using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode PDF processing category, showing how to combine Aspose.Pdf document handling with the BarCodeReader API. It covers opening encrypted PDFs, converting pages to raster images, and extracting barcode data—common tasks for developers automating document scanning, invoice processing, or archival workflows.
// Prompt: Process encrypted PDF files by providing password to BarCodeReader and extracting barcode data.
// Tags: pdf, encryption, password, barcode, read, aspnet, aspose.pdf, aspose.barcode, decode, allsupportedtypes

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that reads barcodes from a password‑protected PDF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional command‑line arguments: PDF path and password.
    /// </summary>
    /// <param name="args">args[0] = PDF file path (default: "encrypted.pdf"); args[1] = password (default: "password")</param>
    static void Main(string[] args)
    {
        // Resolve PDF file path and password from arguments or use defaults.
        string pdfPath = args.Length > 0 ? args[0] : "encrypted.pdf";
        string password = args.Length > 1 ? args[1] : "password";

        // Verify that the specified PDF file exists.
        if (!File.Exists(pdfPath))
        {
            Console.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // Open the encrypted PDF document using the supplied password.
            using (var pdfDoc = new Document(pdfPath, password))
            {
                // Initialize a PDF converter to render pages as images.
                using (var pdfConverter = new PdfConverter(pdfDoc))
                {
                    // Enable barcode optimization for better recognition performance.
                    pdfConverter.RenderingOptions.BarcodeOptimization = true;
                    // Set rendering resolution (DPI).
                    pdfConverter.Resolution = new Resolution(300);

                    int pageCount = pdfDoc.Pages.Count;

                    // Process each page individually.
                    for (int pageNumber = 1; pageNumber <= pageCount; pageNumber++)
                    {
                        // Configure the converter to work on a single page.
                        pdfConverter.StartPage = pageNumber;
                        pdfConverter.EndPage = pageNumber;
                        pdfConverter.DoConvert();

                        // Capture the rendered page image into a memory stream.
                        using (var imageStream = new MemoryStream())
                        {
                            pdfConverter.GetNextImage(imageStream);
                            imageStream.Position = 0; // Reset stream position for reading.

                            // Use BarCodeReader to detect all supported barcode types in the image.
                            using (var reader = new BarCodeReader(imageStream, DecodeType.AllSupportedTypes))
                            {
                                foreach (var result in reader.ReadBarCodes())
                                {
                                    Console.WriteLine($"Page {pageNumber}: Type={result.CodeTypeName}, Data={result.CodeText}");
                                }
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors encountered during processing.
            Console.WriteLine($"Error processing PDF: {ex.Message}");
        }
    }
}