// Title: Read HIBC LIC barcodes from a multi-page PDF and extract combined data
// Description: Demonstrates how to load a PDF, convert each page to an image, and use Aspose.BarCode to recognize HIBC LIC barcodes, then parse and display combined, primary, or secondary data.
// Category-Description: This example belongs to the Aspose.BarCode PDF barcode recognition category. It shows how to combine Aspose.Pdf (Document, PdfConverter) with Aspose.BarCode (BarCodeReader, ComplexCodetextReader) to detect HIBC LIC (Health Industry Bar Code – License Information Code) symbology in multi‑page documents. Typical use cases include extracting product, lot, expiry, and manufacturing information from scanned PDFs in healthcare or pharmaceutical workflows. Developers often need to render PDF pages to images, configure barcode optimization, and parse complex HIBC data structures.
// Prompt: Read HIBC LIC barcodes from a multi‑page PDF file and extract combined data for each page.
// Tags: barcode, hibc, lic, pdf, aspnet, aspose.barcode, aspose.pdf, barcode recognition, complex codetext, healthcare

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates reading HIBC LIC barcodes from a multi‑page PDF and extracting combined data per page.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Processes up to four pages of the specified PDF, detects HIBC LIC barcodes,
    /// and prints parsed data to the console.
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

        // Load the PDF document using Aspose.Pdf
        using (var pdfDocument = new Document(pdfPath))
        {
            // Determine how many pages to process (limit to 4 for evaluation)
            int totalPages = pdfDocument.Pages.Count;
            int pagesToProcess = Math.Min(totalPages, 4);

            // Initialize a PdfConverter to render PDF pages as images
            using (var pdfConverter = new PdfConverter(pdfDocument))
            {
                // Enable barcode optimization for better recognition performance
                pdfConverter.RenderingOptions.BarcodeOptimization = true;

                // Iterate through each page to be processed
                for (int pageNumber = 1; pageNumber <= pagesToProcess; pageNumber++)
                {
                    // Configure the converter to process a single page
                    pdfConverter.StartPage = pageNumber;
                    pdfConverter.EndPage = pageNumber;
                    pdfConverter.DoConvert();

                    // Capture the rendered page image into a memory stream
                    using (var imageStream = new MemoryStream())
                    {
                        pdfConverter.GetNextImage(imageStream);
                        imageStream.Position = 0; // Reset stream position for reading

                        // Create a BarCodeReader for HIBC QR LIC symbology
                        using (var reader = new BarCodeReader(imageStream, DecodeType.HIBCQRLIC))
                        {
                            bool anyFound = false;

                            // Read all barcodes detected on the current page
                            foreach (BarCodeResult result in reader.ReadBarCodes())
                            {
                                anyFound = true;
                                Console.WriteLine($"Page {pageNumber}: Detected barcode type {result.CodeTypeName}");
                                Console.WriteLine($"Raw CodeText: {result.CodeText}");

                                // Attempt to decode the complex HIBC LIC codetext
                                var complex = ComplexCodetextReader.TryDecodeHIBCLIC(result.CodeText);

                                if (complex is HIBCLICCombinedCodetext combined)
                                {
                                    // Output combined primary and secondary data
                                    Console.WriteLine("Combined Data:");
                                    Console.WriteLine($"  Product or catalog number: {combined.PrimaryData.ProductOrCatalogNumber}");
                                    Console.WriteLine($"  Labeler identification code: {combined.PrimaryData.LabelerIdentificationCode}");
                                    Console.WriteLine($"  Unit of measure ID: {combined.PrimaryData.UnitOfMeasureID}");
                                    Console.WriteLine($"  Expiry date: {combined.SecondaryAndAdditionalData.ExpiryDate}");
                                    Console.WriteLine($"  Quantity: {combined.SecondaryAndAdditionalData.Quantity}");
                                    Console.WriteLine($"  Lot number: {combined.SecondaryAndAdditionalData.LotNumber}");
                                    Console.WriteLine($"  Serial number: {combined.SecondaryAndAdditionalData.SerialNumber}");
                                    Console.WriteLine($"  Date of manufacture: {combined.SecondaryAndAdditionalData.DateOfManufacture}");
                                }
                                else if (complex is HIBCLICPrimaryDataCodetext primary)
                                {
                                    // Output only primary data
                                    Console.WriteLine("Primary Data:");
                                    Console.WriteLine($"  Product or catalog number: {primary.Data.ProductOrCatalogNumber}");
                                    Console.WriteLine($"  Labeler identification code: {primary.Data.LabelerIdentificationCode}");
                                    Console.WriteLine($"  Unit of measure ID: {primary.Data.UnitOfMeasureID}");
                                }
                                else if (complex is HIBCLICSecondaryAndAdditionalDataCodetext secondary)
                                {
                                    // Output only secondary and additional data
                                    Console.WriteLine("Secondary Data:");
                                    Console.WriteLine($"  Expiry date: {secondary.Data.ExpiryDate}");
                                    Console.WriteLine($"  Quantity: {secondary.Data.Quantity}");
                                    Console.WriteLine($"  Lot number: {secondary.Data.LotNumber}");
                                    Console.WriteLine($"  Serial number: {secondary.Data.SerialNumber}");
                                    Console.WriteLine($"  Date of manufacture: {secondary.Data.DateOfManufacture}");
                                    Console.WriteLine($"  Link character: {secondary.LinkCharacter}");
                                }
                                else
                                {
                                    // Handle unrecognized codetext formats
                                    Console.WriteLine("Unrecognized HIBC LIC codetext format.");
                                }
                            }

                            // Inform the user if no barcode was found on the page
                            if (!anyFound)
                            {
                                Console.WriteLine($"Page {pageNumber}: No HIBC LIC barcode detected.");
                            }
                        }
                    }
                }

                // Close the converter and release resources
                pdfConverter.Close();
            }
        }
    }
}