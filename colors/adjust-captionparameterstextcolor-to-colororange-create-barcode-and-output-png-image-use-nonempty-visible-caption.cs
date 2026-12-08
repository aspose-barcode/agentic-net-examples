// Title: Generate Code128 Barcode with Orange Caption and Save as PNG
// Description: This example creates a Code128 barcode, adds a visible orange caption above it, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation with caption customization. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to configure caption visibility, text, and color, then outputs a PNG file. Developers working on barcode creation, visual labeling, or image export can reference this pattern for quick implementation.
// Prompt: Adjust CaptionParameters.TextColor to Color.Orange, create barcode, and output PNG image. Use a nonempty visible caption.
// Tags: code128, caption, color, png, aspose.barcode, barcode generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with an orange caption and saves it as a PNG image.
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

        // Create a BarcodeGenerator for Code128 symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Enable and configure the caption displayed above the barcode.
            generator.Parameters.CaptionAbove.Visible = true;          // Make the caption visible.
            generator.Parameters.CaptionAbove.Text = "Sample Caption"; // Set non‑empty caption text.
            generator.Parameters.CaptionAbove.TextColor = Color.Orange; // Apply orange color to the caption text.

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user that the barcode image has been saved.
        Console.WriteLine($"Barcode image saved to {outputPath}");
    }
}