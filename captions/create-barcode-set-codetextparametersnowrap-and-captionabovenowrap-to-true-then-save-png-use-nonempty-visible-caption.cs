// Title: Generate Code128 barcode with non-wrapping caption and save as PNG
// Description: This example creates a Code128 barcode, disables text wrapping for both the barcode value and the caption placed above it, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation with text formatting options. It uses BarcodeGenerator, EncodeTypes, and CodeTextParameters to control wrapping behavior, and CaptionAbove to add a visible caption. Typical use cases include creating printable labels or product tags where the barcode and accompanying text must stay on a single line without line breaks. Developers working with barcode rendering often need to customize caption visibility and layout, making this example a reference for such scenarios.
// Prompt: Create a barcode, set CodeTextParameters.NoWrap and CaptionAbove.NoWrap to true, then save PNG. Use a nonempty visible caption.
// Tags: code128, barcode generation, caption, nowrap, png, aspose.barcode, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with a non-wrapping caption and saves it as a PNG file.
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

        // Initialize the barcode generator with Code128 symbology and sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Disable wrapping for the barcode's code text.
            generator.Parameters.Barcode.CodeTextParameters.NoWrap = true;

            // Enable and configure a visible caption placed above the barcode.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Sample Caption";
            generator.Parameters.CaptionAbove.NoWrap = true;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}