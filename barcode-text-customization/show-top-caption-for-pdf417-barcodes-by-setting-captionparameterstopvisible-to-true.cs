// Title: PDF417 barcode with top caption
// Description: Demonstrates how to generate a PDF417 barcode and display a caption above it.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and caption parameters to customize barcode appearance. Developers often need to add human‑readable text above or below barcodes for labeling, inventory, or document scanning scenarios. The snippet shows typical settings for rows, X‑dimension, and caption styling, useful for quick integration in .NET applications.
// Prompt: Show top caption for PDF417 barcodes by setting CaptionParameters.Top.Visible to true.
// Tags: pdf417, caption, barcode, generation, aspnet, csharp, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a PDF417 barcode with a visible top caption and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode and saves the image.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the temporary directory.
        string outputPath = Path.Combine(Path.GetTempPath(), "Pdf417TopCaption.png");

        // Initialize the barcode generator with PDF417 symbology and sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample"))
        {
            // Set the number of rows for the PDF417 barcode.
            generator.Parameters.Barcode.Pdf417.Rows = 12;

            // Define the X-dimension (module width) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Enable the caption above the barcode and configure its text and font size.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Top Caption";
            generator.Parameters.CaptionAbove.Font.Size.Point = 14f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}