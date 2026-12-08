// Title: Generate UPC‑A barcode with GS1 Code128 coupon and embed in HTML
// Description: This example creates a UPC‑A barcode that contains a GS1 Code128 coupon (AI 8102), saves it as a PNG image, and then builds a simple HTML page that displays the barcode.
// Category-Description: Demonstrates Aspose.BarCode generation features for product labeling and coupon integration. It uses the BarcodeGenerator class with EncodeTypes.UpcaGs1Code128Coupon and BarCodeImageFormat to produce image files, a common task for retail and marketing applications where developers need to embed barcodes in web pages or documents.
// Prompt: Produce a UPC‑A barcode with a GS1 Code128 coupon, then embed the image into an HTML page.
// Tags: upc-a,gs1,code128,coupon,barcode,generation,image,html,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a UPC‑A barcode with a GS1 Code128 coupon and embedding it in an HTML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode image, writes an HTML page, and outputs file locations.
    /// </summary>
    static void Main()
    {
        // Determine output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDir);

        // Paths for the barcode image and the HTML file
        string imagePath = Path.Combine(outputDir, "upc_a_coupon.png");
        string htmlPath = Path.Combine(outputDir, "barcode.html");

        // UPC‑A code (12 digits) with GS1 Code128 coupon (AI 8102) and a short offer code
        string codeText = "123456789012(8102)03";

        // Create barcode generator for UPC‑A with GS1 Code128 coupon
        using (var generator = new BarcodeGenerator(EncodeTypes.UpcaGs1Code128Coupon, codeText))
        {
            // Set X‑dimension (module width) to 2 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the barcode as a PNG image
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Build simple HTML content that references the generated image
        string htmlContent = $"<html><body><h2>UPC‑A with GS1 Code128 Coupon</h2><img src=\"{Path.GetFileName(imagePath)}\" alt=\"Barcode\"/></body></html>";

        // Write the HTML file to disk
        File.WriteAllText(htmlPath, htmlContent);

        // Inform the user where the files were saved
        Console.WriteLine($"Barcode image saved to: {imagePath}");
        Console.WriteLine($"HTML page saved to: {htmlPath}");
    }
}