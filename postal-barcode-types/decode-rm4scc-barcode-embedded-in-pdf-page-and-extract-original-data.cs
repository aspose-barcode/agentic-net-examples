// Title: Decode RM4SCC barcode from PDF pages
// Description: Demonstrates how to render each page of a PDF to an image and use Aspose.BarCode to decode RM4SCC barcodes embedded in the pages.
// Category-Description: This example belongs to the Aspose.BarCode for .NET barcode recognition category, illustrating the use of Document (Aspose.Pdf) to convert PDF pages to images and BarCodeReader (Aspose.BarCode) to extract RM4SCC symbology data. Typical use cases include processing invoices, shipping documents, or any PDF containing RM4SCC barcodes to retrieve encoded information programmatically.
// Prompt: Decode an RM4SCC barcode embedded in a PDF page and extract the original data.
// Tags: rm4scc, barcode, decoding, pdf, aspose.barcode, aspose.pdf, image rendering, barcode recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Pdf;
using Aspose.Pdf.Devices;

/// <summary>
/// Sample program that reads a PDF file, renders each page to a PNG image,
/// and decodes any RM4SCC barcodes found on the pages using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Accepts an optional command‑line argument specifying the PDF file path.
    /// </summary>
    /// <param name="args">Command‑line arguments.</param>
    static void Main(string[] args)
    {
        // Determine PDF file path: use first argument or fallback to "sample.pdf"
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
            int pageCount = pdfDoc.Pages.Count;
            Console.WriteLine($"Processing PDF with {pageCount} page(s).");

            // Iterate through each page in the PDF
            for (int i = 1; i <= pageCount; i++)
            {
                // Render the current page to a memory stream as a PNG image (300 DPI)
                using (MemoryStream pageStream = new MemoryStream())
                {
                    PngDevice pngDevice = new PngDevice(new Resolution(300));
                    pngDevice.Process(pdfDoc.Pages[i], pageStream);
                    pageStream.Position = 0; // Reset stream position for reading

                    // Set up barcode reader to look for RM4SCC symbology
                    BaseDecodeType decodeType = DecodeType.RM4SCC;
                    using (BarCodeReader reader = new BarCodeReader(pageStream, decodeType))
                    {
                        // Attempt to read barcodes from the rendered image
                        BarCodeResult[] results = reader.ReadBarCodes();

                        if (results.Length == 0)
                        {
                            Console.WriteLine($"Page {i}: No RM4SCC barcode detected.");
                        }
                        else
                        {
                            // Output each detected barcode's type and decoded text
                            foreach (BarCodeResult result in results)
                            {
                                Console.WriteLine($"Page {i}: Barcode type: {result.CodeTypeName}, Data: {result.CodeText}");
                            }
                        }
                    }
                }
            }
        }
    }
}