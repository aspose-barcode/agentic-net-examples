// Title: Generate Code128 Barcode with Green Background and Save as PNG
// Description: This example creates a Code128 barcode, sets the background color to green, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class and BaseGenerationParameters. Typical scenarios include creating custom-styled barcodes for product labeling, inventory tracking, or marketing materials. Developers often adjust visual parameters such as colors, fonts, and image formats to match branding requirements.
// Prompt: Generate a barcode, set BaseGenerationParameters.BackColor to Color.Green, and save PNG.
// Tags: code128, barcode generation, background color, png, aspose.barcode, aspose.drawing

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with a green background and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated barcode image.
        string outputPath = "barcode.png";

        // Initialize the barcode generator with the desired symbology (Code128) and data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Set the background color of the barcode to green.
            generator.Parameters.BackColor = Color.Green;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user that the barcode has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}