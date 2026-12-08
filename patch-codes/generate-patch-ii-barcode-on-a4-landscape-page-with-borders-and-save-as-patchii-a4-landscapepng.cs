// Title: Generate Patch II barcode on A4 landscape with border
// Description: Demonstrates creating a Patch Code (Patch II) barcode on an A4 landscape page, adding a visible border, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure Patch Code parameters, page layout, and visual styling using the BarcodeGenerator class. Typical use cases include generating printable barcodes for forms, labels, or documents where specific page orientation and border requirements are needed. Developers often need to set encoding type, patch format, border visibility, and output format when creating barcodes programmatically.
// Prompt: Generate Patch II barcode on an A4 landscape page with borders and save as PatchII_A4_Landscape.png.
// Tags: patchcode, patchii, a4, landscape, border, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Patch II barcode on an A4 landscape page with a border and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures its parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "PatchII_A4_Landscape.png");

        // Initialize the barcode generator for Patch Code symbology with the text "Patch II"
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch II"))
        {
            // Set the patch format to A4 landscape orientation
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.A4_LANDSCAPE;

            // Enable a visible border around the barcode
            generator.Parameters.Border.Visible = true;
            // Set border width to 2 pixels
            generator.Parameters.Border.Width.Pixels = 2f;
            // Set border color to black
            generator.Parameters.Border.Color = Color.Black;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}