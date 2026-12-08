// Title: Generate Code128 Barcode with Colored Caption and Background, Export as PNG
// Description: This example creates a Code128 barcode, sets a lavender background, adds a visible caption with olive text, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode generation features, focusing on BaseGenerationParameters for background color and CaptionParameters for caption styling. Typical use cases include customizing barcode appearance for branding or UI display. Developers often need to adjust colors, visibility, and text of captions while generating common symbologies like Code128, QR, etc.
// Prompt: Create barcode with CaptionParameters.TextColor Olive and BaseGenerationParameters.BackColor Lavender, export PNG. Use a nonempty visible caption.
// Tags: code128, barcode generation, caption, background color, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with customized background and caption colors,
/// then saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the output PNG file.
        string outPath = Path.Combine(outputDir, "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the background color of the barcode image to Lavender.
            generator.Parameters.BackColor = Color.Lavender;

            // Configure the caption that appears above the barcode.
            generator.Parameters.CaptionAbove.Visible = true;          // Make the caption visible.
            generator.Parameters.CaptionAbove.Text = "Sample Caption"; // Set the caption text.
            generator.Parameters.CaptionAbove.TextColor = Color.Olive; // Set caption text color to Olive.

            // Save the generated barcode as a PNG file.
            generator.Save(outPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outPath}");
    }
}