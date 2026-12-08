// Title: Generate a Code128 barcode with custom colors and captions
// Description: Demonstrates creating a Code128 barcode image with custom bar, background, text, and caption colors in a single generation step.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce customized barcode images. Typical use cases include branding, UI integration, and printing where specific color schemes and captions are required. Developers often need to adjust visual elements such as bar color, background, human‑readable text, and additional captions in one generation call.
// Prompt: Create a barcode with custom bar, background, text, and caption colors in a single generation step.
// Tags: code128, barcode, color, caption, generation, png, aspose.barcode, aspnet

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with customized colors and captions.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, applies visual customizations, and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "custom_color_barcode.png");

        // Initialize the barcode generator for Code128 with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the background color of the entire image.
            generator.Parameters.BackColor = Aspose.Drawing.Color.LightGray;

            // Set the foreground (bar) color of the barcode.
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.DarkBlue;

            // Set the color of the human‑readable text displayed below the barcode.
            generator.Parameters.Barcode.CodeTextParameters.Color = Aspose.Drawing.Color.DarkRed;

            // Configure the top caption: make it visible, set its text, and define its color.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Top Caption";
            generator.Parameters.CaptionAbove.TextColor = Aspose.Drawing.Color.Green;

            // Configure the bottom caption: make it visible, set its text, and define its color.
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Bottom Caption";
            generator.Parameters.CaptionBelow.TextColor = Aspose.Drawing.Color.Purple;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}