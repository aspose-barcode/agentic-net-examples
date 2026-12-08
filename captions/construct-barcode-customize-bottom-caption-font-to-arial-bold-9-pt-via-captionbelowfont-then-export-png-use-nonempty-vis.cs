// Title: Generate Code128 barcode with custom caption font and save as PNG
// Description: This example creates a Code128 barcode, sets a visible caption below with Arial bold 9‑pt font, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation with caption customization. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to configure barcode parameters, modify caption font properties, and export the result. Developers working on barcode creation, label printing, or document automation often need to adjust caption appearance and output formats, making this pattern a common reference.
// Prompt: Construct a barcode, customize the bottom caption font to Arial bold 9 pt via CaptionBelow.Font, then export PNG. Use a nonempty visible caption.
// Tags: code128, caption, font, png, aspose.barcode, barcode generation, image export

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with a customized caption
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path.
        const string outputPath = "barcode.png";

        // Create a BarcodeGenerator for Code128 with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Enable the caption below the barcode.
            generator.Parameters.CaptionBelow.Visible = true;

            // Set the caption text.
            generator.Parameters.CaptionBelow.Text = "Sample Caption";

            // Configure the caption font: Arial, bold, 9 pt.
            generator.Parameters.CaptionBelow.Font.FamilyName = "Arial";
            generator.Parameters.CaptionBelow.Font.Style = FontStyle.Bold;
            generator.Parameters.CaptionBelow.Font.Size.Point = 9f;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}