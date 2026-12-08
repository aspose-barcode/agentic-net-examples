// Title: Generate Code128 Barcode with Teal Colors and Visible Caption, Save as JPEG
// Description: Demonstrates how to set the barcode bar color and caption text color to teal, enable a visible caption, and save the resulting Code128 barcode as a JPEG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to customize barcode appearance. Typical scenarios include branding barcodes with corporate colors and adding readable captions for inventory or packaging labels. Developers often need to adjust bar and caption colors, toggle caption visibility, and export to common image formats.
// Prompt: Set CaptionParameters.TextColor and BarcodeParameters.BarColor to Color.Teal, generate barcode, and save JPEG. Use a nonempty visible caption.
// Tags: code128, barcode generation, color customization, caption, jpeg, aspose.barcode, aspnet, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Code128 barcode with teal-colored bars and caption,
/// then saves the result as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "barcode.jpg");

        // Initialize the barcode generator with Code128 symbology and sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the barcode bar color to teal.
            generator.Parameters.Barcode.BarColor = Color.Teal;

            // Enable a visible caption above the barcode.
            generator.Parameters.CaptionAbove.Visible = true;
            // Set the caption text.
            generator.Parameters.CaptionAbove.Text = "Sample Caption";
            // Set the caption text color to teal.
            generator.Parameters.CaptionAbove.TextColor = Color.Teal;

            // Save the generated barcode as a JPEG image.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}