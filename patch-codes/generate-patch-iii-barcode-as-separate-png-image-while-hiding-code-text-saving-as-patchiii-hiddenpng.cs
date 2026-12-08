// Title: Generate Patch Code III barcode as PNG with hidden code text
// Description: Demonstrates how to create a Patch Code III barcode, hide the human‑readable text, and save it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.PatchCode. It shows typical steps such as configuring CodeTextParameters, selecting image format, and saving the result. Developers working with barcode creation, especially Patch Code symbologies, can reference this pattern for custom barcode rendering and output handling.
// Prompt: Generate Patch III barcode as separate PNG image while hiding code text, saving as PatchIII_Hidden.png.
// Tags: patchcode, barcode, generation, png, hidecodetext, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Patch Code III barcode,
/// hides the human‑readable code text, and saves the image as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "PatchIII_Hidden.png");

        // Create a BarcodeGenerator for Patch Code symbology with the desired code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch III"))
        {
            // Hide the human‑readable code text so only the barcode graphic is saved.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Patch III barcode saved to: {outputPath}");
    }
}