// Title: Batch decode Swiss Post Parcel additional service code barcodes from PDF
// Description: Demonstrates generating Swiss Post Parcel barcodes, embedding them into a PDF, and batch decoding them to retrieve the human‑readable service codes.
// Category-Description: This example belongs to the Aspose.BarCode PDF integration category, showcasing how to use BarcodeGenerator, BarCodeReader, and Aspose.Pdf classes to create, embed, and recognize barcodes in PDF documents. Typical use cases include automated processing of shipping labels, parcel tracking, and bulk barcode extraction from existing PDFs. Developers often need to generate barcodes, add them to PDFs, and later decode them in batch for data extraction or validation.
// Prompt: Perform batch decoding of Swiss Post Parcel additional service code barcodes from a PDF and extract human‑readable text.
// Tags: swisspostparcel, barcode, batch decoding, pdf, aspose.barcode, aspose.pdf, generation, recognition

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;

/// <summary>
/// Demonstrates batch generation and decoding of Swiss Post Parcel additional service code barcodes within a PDF.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates barcode images, embeds them into a PDF, then reads them back and prints the decoded values.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for intermediate files
        string tempFolder = Path.Combine(Path.GetTempPath(), "SwissPostBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Sample Swiss Post Parcel additional service codes (evaluation limit of 3 items)
        List<string> serviceCodes = new List<string> { "0327", "0341", "0470" };
        int maxItems = Math.Min(serviceCodes.Count, 3);

        // Generate barcode images and store them in memory streams
        List<MemoryStream> barcodeStreams = new List<MemoryStream>();
        for (int i = 0; i < maxItems; i++)
        {
            string code = serviceCodes[i];
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, code))
            {
                // Configure barcode appearance
                generator.Parameters.Barcode.XDimension.Pixels = 2f;
                generator.Parameters.Barcode.BarHeight.Pixels = 40f;

                // Save barcode to a memory stream
                var ms = new MemoryStream();
                generator.Save(ms, BarCodeImageFormat.Png);
                ms.Position = 0;
                barcodeStreams.Add(ms);
            }
        }

        // Create a PDF document and embed each barcode image on a separate page
        string pdfPath = Path.Combine(tempFolder, "Barcodes.pdf");
        using (Document pdfDoc = new Document())
        {
            foreach (var stream in barcodeStreams)
            {
                Page page = pdfDoc.Pages.Add();
                var pdfImage = new Aspose.Pdf.Image
                {
                    ImageStream = stream,
                    FixWidth = 200.0,
                    FixHeight = 100.0,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                page.Paragraphs.Add(pdfImage);
            }
            pdfDoc.Save(pdfPath);
        }

        // Decode barcodes from each page of the PDF
        using (Document pdfDoc = new Document(pdfPath))
        {
            using (PdfConverter converter = new PdfConverter(pdfDoc))
            {
                int pageCount = pdfDoc.Pages.Count;
                for (int pageNum = 1; pageNum <= pageCount; pageNum++)
                {
                    // Convert the current page to an image stream
                    converter.StartPage = pageNum;
                    converter.EndPage = pageNum;
                    converter.DoConvert();

                    using (MemoryStream imageStream = new MemoryStream())
                    {
                        converter.GetNextImage(imageStream);
                        imageStream.Position = 0;

                        // Read and output barcode information from the image
                        using (BarCodeReader reader = new BarCodeReader(imageStream, DecodeType.SwissPostParcel))
                        {
                            BarCodeResult[] results = reader.ReadBarCodes();
                            foreach (BarCodeResult result in results)
                            {
                                Console.WriteLine($"Page {pageNum}: Type={result.CodeTypeName}, Text={result.CodeText}");
                            }
                        }
                    }
                }
                converter.Close();
            }
        }

        // Cleanup temporary files and streams
        try
        {
            foreach (var ms in barcodeStreams)
            {
                ms.Dispose();
            }
            if (File.Exists(pdfPath))
                File.Delete(pdfPath);
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored - cleanup best effort
        }
    }
}