// Title: Generate Code128 barcode with green caption and save as JPEG
// Description: Demonstrates setting a visible caption with a custom text color, generating a Code128 barcode, and saving it as a JPEG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure caption parameters (visibility, text, and color) using the BarcodeGenerator class. Typical use cases include adding descriptive text to barcodes for labeling or branding purposes. Developers often need to customize caption appearance before rendering barcodes to various image formats.
// Prompt: Configure CaptionParameters.TextColor to Color.FromArgb(50,205,50), generate barcode, and store JPEG. Use a nonempty visible caption.
// Tags: code128, caption, textcolor, jpeg, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates barcode generation with a custom caption and saves the result as a JPEG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a Code128 barcode with a visible green caption and writes it to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.jpg");

        // Initialize the barcode generator with Code128 symbology and data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Enable caption above the barcode and set its text
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Sample Caption";

            // Set caption text color to a shade of green (RGB: 50,205,50)
            generator.Parameters.CaptionAbove.TextColor = Color.FromArgb(50, 205, 50);

            // Save the generated barcode as a JPEG image
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}