// Title: Generate QR Code with Top Caption Aligned Left and Save as PNG
// Description: This example creates a QR code, adds a visible caption above it, aligns the caption to the left, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation with caption customization. The example uses BarcodeGenerator, EncodeTypes, BarCodeImageFormat, and TextAlignment to produce a QR code, configure a top caption (visibility, text, alignment, font size), and export the result as a PNG image. Ideal for developers needing quick barcode creation with descriptive labels in reporting, packaging, or UI scenarios.
// Prompt: Create a QR code, enable top caption visibility, align left, and save as PNG. Use a nonempty visible caption.
// Tags: qr code, caption, alignment, png, aspose.barcode, generation, barcodegenerator, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR code with a visible top caption aligned to the left and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_with_caption.png");

        // Initialize the barcode generator for a QR code with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "https://example.com"))
        {
            // Enable the caption above the barcode and set its text.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Top Caption";

            // Align the caption to the left side.
            generator.Parameters.CaptionAbove.Alignment = TextAlignment.Left;

            // Set the caption font size to 12 points.
            generator.Parameters.CaptionAbove.Font.Size.Point = 12f;

            // Save the generated barcode with caption as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the PNG file was saved.
        Console.WriteLine($"QR code saved to {outputPath}");
    }
}