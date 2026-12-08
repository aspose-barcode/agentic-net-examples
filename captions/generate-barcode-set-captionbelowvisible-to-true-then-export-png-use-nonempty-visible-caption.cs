// Title: Generate Code128 barcode with visible caption and export to PNG
// Description: This example creates a Code128 barcode, adds a visible caption below it, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode generation features such as setting barcode parameters, adding captions, and exporting images. Uses core classes like BarcodeGenerator, EncodeTypes, and BarCodeImageFormat. Ideal for developers needing to customize barcode appearance and produce raster image outputs for web or print.
// Prompt: Generate a barcode, set CaptionBelow.Visible to true, then export PNG. Use a nonempty visible caption.
// Tags: barcode, code128, caption, png, aspose.barcode, generation, image-export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with a visible caption and saves it as a PNG image.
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

        // Create a BarcodeGenerator for Code128 symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Enable the caption below the barcode and set its text.
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Sample Caption";

            // Optionally adjust the caption font size.
            generator.Parameters.CaptionBelow.Font.Size.Point = 12f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}