// Title: Generate Code128 barcode with custom colors and caption
// Description: Demonstrates creating a Code128 barcode with blue bars, white background, and a red caption above, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to customize barcode appearance using the BarcodeGenerator class. It covers setting bar color, background color, and caption properties, which are common tasks when creating branded or readable barcodes for packaging, inventory, or labeling applications. Developers often need to adjust visual styles to match corporate branding or improve scan reliability.
// Prompt: Generate a Code128 barcode with blue bars, white background, and red caption, saving to PNG.
// Tags: code128, barcode, generation, png, aspose.barcode, aspose.drawing, color, caption

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with customized colors and a caption,
/// then saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Initialize the barcode generator with Code128 symbology and the desired data.
        var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456");

        // Set the barcode bar color to blue.
        generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Blue;

        // Set the background color of the image to white.
        generator.Parameters.BackColor = Aspose.Drawing.Color.White;

        // Enable the caption above the barcode, set its text, and color it red.
        generator.Parameters.CaptionAbove.Visible = true;
        generator.Parameters.CaptionAbove.Text = "Sample Caption";
        generator.Parameters.CaptionAbove.TextColor = Aspose.Drawing.Color.Red;

        // Save the generated barcode as a PNG file.
        generator.Save("code128.png", BarCodeImageFormat.Png);

        // Inform the user that the file has been saved.
        Console.WriteLine("Barcode saved to code128.png");
    }
}