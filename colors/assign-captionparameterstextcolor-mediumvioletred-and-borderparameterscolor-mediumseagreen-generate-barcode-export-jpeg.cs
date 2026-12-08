// Title: Generate Code128 Barcode with Colored Caption and Border, Export as JPEG
// Description: Demonstrates how to create a Code128 barcode, add a visible caption with a custom text color, apply a colored border, and save the result as a JPEG image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating the use of BarcodeGenerator, BorderParameters, and CaptionParameters to customize visual appearance. Typical scenarios include adding branding or descriptive text to barcodes and highlighting them with borders before exporting to common image formats. Developers often need to adjust colors, fonts, and border styles to meet design guidelines, and this snippet shows the essential API calls.
// Prompt: Assign CaptionParameters.TextColor MediumVioletRed and BorderParameters.Color MediumSeaGreen, generate barcode, export JPEG. Use a visible border and a nonempty visible caption.
// Tags: code128, barcode, caption, border, jpeg, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates barcode generation with custom caption and border.
/// </summary>
class Program
{
    /// <summary>
    /// Creates a Code128 barcode with a colored caption and border, then saves it as a JPEG.
    /// </summary>
    static void Main(string[] args)
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.jpg");

        // Initialize the barcode generator with Code128 symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Configure a visible border with a custom color and style.
            generator.Parameters.Border.Visible = true;
            generator.Parameters.Border.Color = Color.MediumSeaGreen;
            generator.Parameters.Border.Width.Pixels = 2f;
            generator.Parameters.Border.DashStyle = BorderDashStyle.Solid;

            // Configure a visible caption placed above the barcode with custom text and color.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Sample Caption";
            generator.Parameters.CaptionAbove.TextColor = Color.MediumVioletRed;
            generator.Parameters.CaptionAbove.Font.Size.Point = 12f;

            // Save the generated barcode image as a JPEG file.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}