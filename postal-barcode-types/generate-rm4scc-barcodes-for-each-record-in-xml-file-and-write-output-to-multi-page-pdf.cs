// Title: Generate RM4SCC Barcodes from XML and Export to Multi‑Page PDF
// Description: Demonstrates reading codes from an XML file, creating RM4SCC barcodes, and compiling them into a multi‑page PDF document.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use BarcodeGenerator (EncodeTypes.RM4SCC) together with Aspose.Pdf to produce printable barcode documents. Typical scenarios include batch barcode creation from data sources such as XML, CSV, or databases, and exporting the results to PDF for distribution or archival. Developers working with barcode automation often need to combine barcode rendering with PDF composition, and this snippet illustrates the core API workflow.
// Prompt: Generate RM4SCC barcodes for each record in an XML file and write output to a multi‑page PDF.
// Tags: rm4scc, barcode generation, xml, pdf, aspose.barcode, aspose.pdf, multi-page, c#

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Pdf;

/// <summary>
/// Reads barcode data from an XML file, generates RM4SCC barcodes,
/// and writes them to a multi‑page PDF document.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the XML parsing, barcode generation,
    /// PDF creation, and cleanup steps.
    /// </summary>
    static void Main()
    {
        // Define the path to the source XML file.
        string xmlPath = "records.xml";

        // If the XML file does not exist, create a sample file with a few records.
        if (!File.Exists(xmlPath))
        {
            var sampleXml = new XDocument(
                new XElement("Records",
                    new XElement("Record", new XElement("Code", "123456ASPOSE")),
                    new XElement("Record", new XElement("Code", "ABCDEF1234")),
                    new XElement("Record", new XElement("Code", "9876543210")),
                    new XElement("Record", new XElement("Code", "ZXCVBNM123"))
                )
            );
            sampleXml.Save(xmlPath);
        }

        // Load the XML document and extract non‑empty barcode strings.
        XDocument doc = XDocument.Load(xmlPath);
        IEnumerable<string> codes = doc.Root
            .Elements("Record")
            .Select(r => (string)r.Element("Code"))
            .Where(c => !string.IsNullOrWhiteSpace(c));

        // Limit the number of generated pages to avoid excessively large PDFs.
        const int maxPages = 4;
        var barcodeStreams = new List<MemoryStream>();
        int count = 0;

        // Generate a PNG image for each barcode and store it in memory.
        foreach (string code in codes)
        {
            if (count >= maxPages) break;

            using (var generator = new BarcodeGenerator(EncodeTypes.RM4SCC, code))
            {
                // Configure visual appearance of the barcode.
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Parameters.Barcode.BarHeight.Pixels = 50;

                var ms = new MemoryStream();
                generator.Save(ms, BarCodeImageFormat.Png);
                ms.Position = 0; // Reset stream position for later reading.
                barcodeStreams.Add(ms);
            }

            count++;
        }

        // Define the output PDF file path.
        string pdfPath = "RM4SCC_Barcodes.pdf";

        // Create a PDF document and add one page per barcode image.
        using (var pdfDoc = new Document())
        {
            foreach (var stream in barcodeStreams)
            {
                var page = pdfDoc.Pages.Add();

                var img = new Aspose.Pdf.Image
                {
                    ImageStream = stream,
                    FixWidth = 200,
                    FixHeight = 200,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };

                page.Paragraphs.Add(img);
            }

            pdfDoc.Save(pdfPath);
        }

        // Release all memory streams used for barcode images.
        foreach (var stream in barcodeStreams)
        {
            stream.Dispose();
        }

        // Inform the user where the PDF was saved.
        Console.WriteLine($"Generated PDF with {barcodeStreams.Count} page(s) at '{Path.GetFullPath(pdfPath)}'.");
    }
}