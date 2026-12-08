// Title: Export Barcode to EMF and Convert to PDF
// Description: Demonstrates generating a Code 39 barcode, saving it as an EMF vector image, and embedding that image into a PDF using Aspose.Pdf.
// Category-Description: This example belongs to the Aspose.BarCode image export and Aspose.Pdf document creation category. It showcases the BarcodeGenerator class for creating barcodes, the BarCodeImageFormat enum for exporting vector graphics, and the Aspose.Pdf Document API for embedding images into PDF pages. Developers often need to generate high‑resolution barcodes for print media and then combine them with other document content, making this pattern a common requirement in reporting, invoicing, and label‑generation solutions.
/// Prompt: Export a barcode as an EMF file, then convert it to PDF using a third‑party library.
/// Tags: barcode, code39, export, emf, pdf, aspose.barcode, aspose.pdf, image conversion

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Pdf;

/// <summary>
/// Generates a Code 39 barcode, saves it as an EMF file, and embeds the EMF into a PDF document.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, EMF export, and PDF creation.
    /// </summary>
    static void Main()
    {
        // Define output directory in the system temporary folder
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Paths for the intermediate EMF file and the final PDF file
        string emfPath = Path.Combine(outputDir, "barcode.emf");
        string pdfPath = Path.Combine(outputDir, "barcode.pdf");

        // ------------------------------------------------------------
        // Generate barcode and save it as an EMF vector image
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "123456789"))
        {
            // Set barcode foreground and background colors
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;

            try
            {
                // Export the barcode to EMF format
                generator.Save(emfPath, BarCodeImageFormat.Emf);
            }
            catch (Exception ex)
            {
                // EMF export requires a licensed version of Aspose.BarCode
                if (ex.Message.Contains("evaluation"))
                {
                    Console.WriteLine("EMF export requires a valid Aspose.BarCode license.");
                    return;
                }
                throw;
            }
        }

        // ------------------------------------------------------------
        // Embed the EMF image into a new PDF document
        // ------------------------------------------------------------
        using (var emfStream = new FileStream(emfPath, FileMode.Open, FileAccess.Read))
        {
            // Create a new PDF document and add a page
            var pdfDoc = new Document();
            var page = pdfDoc.Pages.Add();

            // Configure the image to be placed on the PDF page
            var pdfImage = new Aspose.Pdf.Image
            {
                ImageStream = emfStream,
                FixWidth = 200,   // Desired width in points
                FixHeight = 100,  // Desired height in points
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            // Add the image to the page's paragraph collection
            page.Paragraphs.Add(pdfImage);

            // Save the PDF document to the specified path
            pdfDoc.Save(pdfPath);
        }

        // Output the locations of the generated files
        Console.WriteLine($"EMF saved to: {emfPath}");
        Console.WriteLine($"PDF saved to: {pdfPath}");
    }
}