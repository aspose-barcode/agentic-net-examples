// Title: Generate a DataBar Stacked barcode with 2D component and embed in PDF
// Description: Demonstrates setting DataBar stacked aspect ratio to 12, enabling the 2D composite component, and saving the result as a PDF file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DataBar stacked symbology configuration and PDF integration. It showcases the use of BarcodeGenerator, DataBar parameters, and Aspose.Pdf Document classes to create printable barcode documents, a common requirement for retail and logistics applications.
// Prompt: Set DataBar stacked parameters aspect ratio twelve, enable 2D component, generate PDF output.
// Tags: databar, stacked, aspectratio, 2dcomponent, pdf, aspose.barcode, aspose.pdf, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Pdf;

/// <summary>
/// Demonstrates creating a DataBar Stacked barcode with a 2D composite component,
/// configuring its aspect ratio, and embedding the barcode image into a PDF document.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, embeds it in a PDF, and saves the file.
    /// </summary>
    static void Main()
    {
        // Define the output PDF file path in the current working directory.
        string outputPdfPath = Path.Combine(Directory.GetCurrentDirectory(), "DataBarStacked.pdf");

        // Create a BarcodeGenerator for DataBar Stacked symbology with sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.DatabarStacked, "(01)12345678901231"))
        {
            // Configure DataBar specific parameters.
            generator.Parameters.Barcode.DataBar.AspectRatio = 12f;                 // Set aspect ratio to 12.
            generator.Parameters.Barcode.DataBar.Is2DCompositeComponent = true;   // Enable the 2D composite component.

            // Render the barcode to a memory stream in PNG format.
            using (var imageStream = new MemoryStream())
            {
                generator.Save(imageStream, BarCodeImageFormat.Png);
                imageStream.Position = 0; // Reset stream position for reading.

                // Create a new PDF document and add a page.
                using (var pdfDoc = new Document())
                {
                    var page = pdfDoc.Pages.Add();

                    // Create an Aspose.Pdf.Image object from the barcode stream.
                    var pdfImage = new Aspose.Pdf.Image
                    {
                        ImageStream = imageStream,
                        // Optional sizing and alignment for the image within the PDF page.
                        FixWidth = 200,
                        FixHeight = 100,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    };

                    // Add the image to the page's paragraph collection.
                    page.Paragraphs.Add(pdfImage);

                    // Save the PDF document to the specified path.
                    pdfDoc.Save(outputPdfPath);
                }
            }
        }

        // Inform the user where the PDF has been saved.
        Console.WriteLine($"PDF generated at: {outputPdfPath}");
    }
}