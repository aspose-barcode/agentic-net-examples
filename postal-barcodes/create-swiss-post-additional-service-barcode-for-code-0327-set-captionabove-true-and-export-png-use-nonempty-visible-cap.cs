// Title: Generate Swiss Post Additional Service Barcode and Export as PNG
// Description: Demonstrates creating a Swiss Post Additional Service barcode (code 0327) with a visible caption above and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It shows how to use the BarcodeGenerator class with EncodeTypes.SwissPostParcel, configure barcode dimensions, enable and style the CaptionAbove property, and export the result to a PNG file. Developers working with postal barcode standards often need to customize visual elements such as captions and image size, making this pattern useful for generating printable barcodes for Swiss Post services.
// Prompt: Create a Swiss Post Additional Service barcode for code 0327, set CaptionAbove true, and export PNG. Use a nonempty visible caption.
// Tags: barcode, generation, swisspost, additionalservice, png, captionabove, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Swiss Post Additional Service barcode,
/// configures a visible caption above the barcode, and saves the image as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "SwissPostAdditionalService.png");

        // Create a barcode generator for Swiss Post Parcel with the data "0327".
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "0327"))
        {
            // Set barcode visual dimensions.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;   // Width of a single module.
            generator.Parameters.Barcode.BarHeight.Pixels = 40f; // Height of the barcode bars.

            // Enable and configure the caption displayed above the barcode.
            generator.Parameters.CaptionAbove.Visible = true;    // Make the caption visible.
            generator.Parameters.CaptionAbove.Text = "AR";       // Non‑empty caption text.
            generator.Parameters.CaptionAbove.Font.Size.Pixels = 24f; // Font size.
            generator.Parameters.CaptionAbove.Font.Style = FontStyle.Bold; // Bold style.

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}