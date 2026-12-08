// Title: Generate Code128 barcode with top and bottom captions and export to PNG
// Description: Demonstrates creating a Code128 barcode, positioning the code text above the bars, adding visible captions above and below the barcode, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use BarcodeGenerator, CodeTextParameters, and Caption settings to customize barcode appearance. Typical use cases include adding descriptive text to barcodes for packaging, labeling, and inventory systems. Developers often need to control caption visibility, location, and styling when integrating barcodes into documents or UI.
// Prompt: Generate a barcode, place code text above and show bottom caption, then export PNG. Use a nonempty visible caption.
// Tags: code128, caption, png, generation, aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates barcode generation with captions and PNG export using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a Code128 barcode, configures text location and captions, and saves as PNG.
    /// </summary>
    static void Main()
    {
        // Output file path
        string outputPath = "barcode.png";

        // Text to encode in the barcode
        string codeText = "123456";

        // Initialize the barcode generator with Code128 symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Position the human‑readable code text above the barcode bars
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Above;

            // Configure the top caption (visible, with custom text and font size)
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Top Caption";
            generator.Parameters.CaptionAbove.Font.Size.Point = 12f;

            // Configure the bottom caption (visible, with custom text and font size)
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Bottom Caption";
            generator.Parameters.CaptionBelow.Font.Size.Point = 12f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}