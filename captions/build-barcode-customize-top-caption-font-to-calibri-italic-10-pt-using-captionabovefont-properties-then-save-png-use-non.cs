// Title: Generate Code128 barcode with top caption font customization and save as PNG
// Description: This example creates a Code128 barcode, adds a visible caption above it, customizes the caption font to Calibri italic 10 pt, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation with caption formatting. The example uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce a barcode, configure caption visibility, text, and font properties via Parameters.CaptionAbove. Typical use cases include adding descriptive text to barcodes for labeling, packaging, or inventory systems where customized font styling is required.
// Prompt: Build a barcode, customize the top caption font to Calibri italic 10 pt using CaptionAbove.Font properties, then save PNG. Use a nonempty visible caption.
// Tags: code128, barcode, caption, font, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with a customized top caption
/// and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "barcode.png");

        // Create a BarcodeGenerator for Code128 symbology with the data "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Enable the caption above the barcode and set its text.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Top Caption";

            // Customize the caption font: Calibri, italic, 10 pt.
            generator.Parameters.CaptionAbove.Font.FamilyName = "Calibri";
            generator.Parameters.CaptionAbove.Font.Style = FontStyle.Italic;
            generator.Parameters.CaptionAbove.Font.Size.Point = 10f;

            // Save the generated barcode image as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}