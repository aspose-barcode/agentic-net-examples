// Title: Generate Code128 barcode and embed as HTML img with data URI
// Description: Demonstrates creating a Code128 barcode, converting it to PNG, and embedding the image directly in an HTML <img> tag using a Base64 data URI.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating how to use BarcodeGenerator, set image resolution, and save to a MemoryStream. Developers often need to embed barcodes in web pages or emails without writing files to disk; this pattern shows the typical workflow with BarCodeImageFormat and data URI encoding.
// Prompt: Embed a generated barcode image into an HTML img tag using a data URI from a MemoryStream.
// Tags: barcode, code128, png, memorystream, datauri, html, aspose.barcode, image generation

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates barcode generation and embedding into HTML using a data URI.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code128 barcode, encodes it as Base64, and prints an HTML img tag.
    /// </summary>
    static void Main()
    {
        // Define the data to encode in the barcode.
        string codeText = "12345678";

        // Initialize the barcode generator with Code128 symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Optional: set image resolution (dots per inch) for higher quality output.
            generator.Parameters.Resolution = 300;

            // Save the generated barcode to a memory stream in PNG format.
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                ms.Position = 0; // Reset stream position to the beginning.

                // Convert the PNG bytes to a Base64 string.
                string base64 = Convert.ToBase64String(ms.ToArray());

                // Build an HTML <img> tag that embeds the image via a data URI.
                string htmlImg = $"<img src=\"data:image/png;base64,{base64}\" alt=\"Barcode\" />";

                // Output the HTML string to the console.
                Console.WriteLine(htmlImg);
            }
        }
    }
}