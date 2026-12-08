// Title: Generate Codabar barcode and embed as Base64 PNG in HTML
// Description: Demonstrates creating a Codabar barcode with specific start/stop symbols, converting it to a PNG image, and embedding the image directly into an HTML file using a data URI.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters (EncodeTypes, Codabar start/stop symbols), render the barcode to a memory stream, and embed the resulting image in HTML. Developers commonly use these APIs—BarcodeGenerator, BarCodeImageFormat, and Aspose.Drawing.Imaging—to produce barcodes for web pages, reports, or email content without writing separate image files.
// Prompt: Generate a Codabar barcode with start symbol B, stop symbol C, and embed the image in an HTML page.
// Tags: codabar, barcode generation, png, html embedding, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Entry point for the Codabar barcode HTML embedding example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a Codabar barcode, encodes it as a Base64 PNG, and writes an HTML file containing the embedded image.
    /// </summary>
    static void Main()
    {
        // Path for the output HTML file
        string outputHtmlPath = "Codabar.html";

        // Create a barcode generator for Codabar with the data "12345"
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "12345"))
        {
            // Set start and stop symbols to B and C respectively
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.B;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.C;

            // Render the barcode to a memory stream in PNG format
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);

                // Convert the PNG bytes to a Base64 string for embedding
                string base64 = Convert.ToBase64String(ms.ToArray());

                // Build a simple HTML page with the barcode image embedded as a data URI
                string html = $"<html><body><img src=\"data:image/png;base64,{base64}\" alt=\"Codabar Barcode\"/></body></html>";

                // Write the HTML content to the output file
                File.WriteAllText(outputHtmlPath, html);
            }
        }

        // Inform the user where the HTML file was saved
        Console.WriteLine($"HTML file with embedded barcode saved to: {Path.GetFullPath(outputHtmlPath)}");
    }
}