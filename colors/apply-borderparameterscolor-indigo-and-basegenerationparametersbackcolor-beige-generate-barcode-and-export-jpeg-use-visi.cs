// Title: Generate Code128 barcode with colored border and beige background, export as JPEG
// Description: Demonstrates how to set a visible indigo border and beige background for a Code128 barcode using Aspose.BarCode, then save it as a JPEG image.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating the use of BarcodeGenerator, BorderParameters, and BaseGenerationParameters. Developers often need to customize barcode appearance—such as border visibility, border color, and background color—before exporting to common image formats like JPEG or PNG. The snippet shows typical steps for configuring visual properties and saving the result.
// Prompt: Apply BorderParameters.Color Indigo and BaseGenerationParameters.BackColor Beige, generate barcode, and export JPEG. Use a visible border.
// Tags: code128, barcode generation, jpeg export, border, background color, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates barcode generation with custom border and background colors.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code128 barcode, applies visual styling, and saves it as a JPEG file.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.jpg");

        // Create a BarcodeGenerator for Code128 with the data "123456"
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Enable border visibility
            generator.Parameters.Border.Visible = true;
            // Set border color to Indigo
            generator.Parameters.Border.Color = Color.Indigo;
            // Set background color to Beige
            generator.Parameters.BackColor = Color.Beige;

            // Save the barcode image as JPEG
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}