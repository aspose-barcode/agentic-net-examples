// Title: Generate Code128 barcode with custom colors and caption
// Description: Creates a Code128 barcode image with black bars, white background, and a green caption displayed below the barcode.
// Category-Description: This example demonstrates Aspose.BarCode generation features, focusing on the BarcodeGenerator class to produce a barcode image. It shows how to configure bar and background colors, add a caption, and save the result in PNG format—common tasks for developers creating product labels, inventory tags, or shipping documents.
// Prompt: Generate a barcode with black bars, white background, and green caption positioned at the bottom.
// Tags: code128, barcode, generation, png, caption, color, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with customized colors and a caption.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the generated barcode image
        string outputPath = Path.Combine(outputDir, "barcode.png");

        try
        {
            // Initialize the barcode generator with Code128 symbology and the desired data
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
            {
                // Set bar color to black and background to white
                generator.Parameters.Barcode.BarColor = Color.Black;
                generator.Parameters.BackColor = Color.White;

                // Configure the caption to appear below the barcode
                generator.Parameters.CaptionBelow.Visible = true;
                generator.Parameters.CaptionBelow.Text = "Green Caption";
                generator.Parameters.CaptionBelow.TextColor = Color.Green;
                generator.Parameters.CaptionBelow.Font.Size.Point = 12f;

                // Save the barcode image as PNG
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the image was saved
            Console.WriteLine($"Barcode image saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}