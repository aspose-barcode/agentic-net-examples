// Title: Centered top caption for QR code
// Description: Demonstrates how to add a top caption to a QR code and align it to the center using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, CaptionParameters, and TextAlignment to customize barcode appearance. Typical use cases include adding descriptive text above barcodes for branding or information purposes. Developers often need to control caption visibility, alignment, and styling when generating barcodes for print or digital media.
// Prompt: Align top caption to center for QR codes by setting CaptionParameters.Top.Alignment to CaptionAlignment.Center.
// Tags: qr code, caption alignment, png, aspose.barcode, aspose.barcode.generation, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a QR code with a centered top caption and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the QR code, configures the caption, and saves the image.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_center_caption.png");

        // Create a BarcodeGenerator for a QR code with the desired data
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Code"))
        {
            // Enable the top caption and set its displayed text
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Top Caption";

            // Align the top caption to the center of the barcode
            generator.Parameters.CaptionAbove.Alignment = TextAlignment.Center;

            // Optionally increase the font size for better visibility
            generator.Parameters.CaptionAbove.Font.Size.Point = 12f;

            // Save the generated barcode image as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image has been saved
        Console.WriteLine($"QR code with centered top caption saved to: {outputPath}");
    }
}