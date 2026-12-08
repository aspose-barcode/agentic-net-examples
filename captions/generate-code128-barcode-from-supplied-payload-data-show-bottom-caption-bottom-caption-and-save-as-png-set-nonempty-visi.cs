// Title: Generate Code128 barcode with bottom caption and save as PNG
// Description: Demonstrates creating a Code128 barcode, adding a visible caption below the barcode, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Code128, configure caption parameters, and export to common image formats. Developers often need to embed barcodes in documents or UI with descriptive text, and this snippet shows the typical steps for such use cases.
// Prompt: Generate a Code128 barcode from supplied payload data, show bottom caption "Bottom Caption" and save as PNG. Set nonempty visible caption text.
// Tags: code128, barcode, caption, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code128 barcode, adds a bottom caption, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the data to encode in the barcode.
        string payload = "1234567890";

        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Create a BarcodeGenerator for Code128 using the specified payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Enable the caption below the barcode and set its text.
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Bottom Caption";

            // Set the font size for the caption (12 points).
            generator.Parameters.CaptionBelow.Font.Size.Point = 12f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}