// Title: Generate Patch III barcode on US Letter portrait page with border
// Description: Demonstrates creating a Patch Code (Patch III) barcode, applying a US Letter portrait page format, adding a visible border, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure page layout, border settings, and image output using the BarcodeGenerator class. Developers commonly use these APIs to produce printable barcodes with specific page sizes and visual styling for documents, labels, and packaging.
// Prompt: Generate Patch III barcode on a US Letter portrait page with borders and save as PatchIII_USLetter_Portrait.png.
// Tags: patchcode, barcode, generation, png, us-letter, border, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Patch III barcode on a US Letter portrait page,
/// adds a visible border, and saves the image as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures page and border settings,
    /// and writes the resulting image to the current directory.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "PatchIII_USLetter_Portrait.png");

        // Initialize the barcode generator for Patch Code symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch III"))
        {
            // Configure the page format to US Letter in portrait orientation.
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.US_Letter;

            // Enable and style a border around the barcode page.
            generator.Parameters.Border.Visible = true;
            generator.Parameters.Border.Width.Pixels = 2f;
            generator.Parameters.Border.Color = Color.Black;

            // Set the human‑readable code text (label) for the barcode.
            generator.CodeText = "Patch III";

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Patch III barcode saved to: {outputPath}");
    }
}