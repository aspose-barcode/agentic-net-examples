// Title: Create Code128 barcode with hidden code text and top caption, save as PNG
// Description: Demonstrates generating a Code128 barcode, hiding the main code text, adding a visible caption above the barcode, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to customize barcode appearance using the BarcodeGenerator class. It covers setting code text visibility, adding captions, and exporting to common image formats—common tasks for developers integrating barcodes into reports, labels, or UI elements.
// Prompt: Create a barcode, hide code text (Location = None) and enable top caption visibility, then save PNG. Use a nonempty visible caption.
// Tags: code128, barcode, hide-code-text, caption, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode, hides its code text,
/// adds a visible caption above the barcode, and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Hide the main barcode text (the encoded value) so it does not appear on the image.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Enable the caption that appears above the barcode and set its text.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Top Caption";

            // Render and save the barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}