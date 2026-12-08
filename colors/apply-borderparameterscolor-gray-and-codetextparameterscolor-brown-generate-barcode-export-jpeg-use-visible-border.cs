// Title: Generate Code128 Barcode with Gray Border and Brown Text, Export as JPEG
// Description: Demonstrates how to create a Code128 barcode, apply a visible gray border and brown code text, and save the image as a JPEG file.
// Category-Description: Shows how to customize barcode appearance using Aspose.BarCode Generation API. The example covers setting border visibility and color, adjusting border width, and changing code text color before exporting to a JPEG image. Developers working with barcode generation often need to style borders and text to match branding or UI requirements, using classes like BarcodeGenerator, BorderParameters, and CodeTextParameters.
// Prompt: Apply BorderParameters.Color Gray and CodeTextParameters.Color Brown, generate barcode, export JPEG. Use a visible border.
// Tags: code128, border, colortext, jpeg, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code128 barcode with customized border and text colors and saving it as a JPEG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates and saves the barcode image.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "barcode.jpg");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Enable the border and set its color to gray.
            generator.Parameters.Border.Visible = true;
            generator.Parameters.Border.Color = Color.Gray;

            // Optionally set the border width (in pixels).
            generator.Parameters.Border.Width.Pixels = 2f;

            // Set the barcode (code text) color to brown.
            generator.Parameters.Barcode.CodeTextParameters.Color = Color.Brown;

            // Save the generated barcode as a JPEG image.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}