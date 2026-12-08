// Title: Generate Patch T barcode on US Letter portrait page and hide code text
// Description: Creates a Patch T barcode, sets the page format to US Letter portrait, hides the human‑readable code text, and saves the image as a PNG file.
// Category-Description: This example demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class with EncodeTypes.PatchCode. It shows how to configure page format, suppress code text display, and export the result to PNG. Developers working with barcode creation for printing, labeling, or document integration often need to adjust layout settings and control visual elements such as code text.
// Prompt: Generate Patch T barcode on a US Letter portrait page, hide code text, and save as PatchT_USLetter_Portrait.png.
// Tags: patchcode, barcode, generation, png, us-letter, portrait, hide-code-text, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a Patch T barcode, configure page format,
/// hide the code text, and save the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "PatchT_USLetter_Portrait.png");

        // Initialize the barcode generator for Patch Code symbology with the value "Patch T".
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch T"))
        {
            // Set the page format to US Letter in portrait orientation.
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.US_Letter;

            // Suppress the human‑readable code text from being rendered.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Patch T barcode saved to: {outputPath}");
    }
}