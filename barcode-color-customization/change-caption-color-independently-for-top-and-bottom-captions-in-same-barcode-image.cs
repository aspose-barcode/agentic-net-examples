// Title: Set Independent Colors for Top and Bottom Captions in a Barcode
// Description: Demonstrates how to assign different text colors to the above and below captions of a barcode image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing caption customization for barcodes. It uses the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to create a barcode, set visibility, text, font size, and distinct colors for top and bottom captions. Developers working with barcode rendering often need to tailor caption appearance for branding or readability, making this pattern a common requirement.
// Prompt: Change the caption color independently for top and bottom captions in the same barcode image.
// Tags: code128, caption, color, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Code128 barcode with independently colored top and bottom captions.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates the barcode and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the generated barcode image.
        string outputPath = Path.Combine(outputDir, "CaptionColors.png");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Configure the top (above) caption: make it visible, set text, color, and font size.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Top Caption";
            generator.Parameters.CaptionAbove.TextColor = Color.Blue;
            generator.Parameters.CaptionAbove.Font.Size.Point = 12f;

            // Configure the bottom (below) caption: make it visible, set text, color, and font size.
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Bottom Caption";
            generator.Parameters.CaptionBelow.TextColor = Color.Red;
            generator.Parameters.CaptionBelow.Font.Size.Point = 12f;

            // Save the barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}