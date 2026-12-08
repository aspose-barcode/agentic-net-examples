// Title: Generate Patch VI barcode on A4 landscape page
// Description: Demonstrates creating a Patch VI barcode, setting it to A4 landscape orientation, hiding the human‑readable text, and saving as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as symbology, layout, and code‑text visibility using the BarcodeGenerator and its Parameters API. Typical use cases include producing printable barcodes for documents, labels, or packaging where specific page formats and visual styles are required. Developers often need to adjust patch code formats, orientation, and hide code text when the barcode is used purely for machine scanning.
// Prompt: Generate Patch VI barcode on an A4 landscape page, hide code text, and save as PatchVI_A4_Landscape.png.
// Tags: patchcode, barcode, generation, png, a4, landscape, hidecodetext, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;

namespace PatchCodeExample
{
    /// <summary>
    /// Example program that generates a Patch VI barcode using Aspose.BarCode.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Creates the barcode, configures its appearance, and saves it to a PNG file.
        /// </summary>
        static void Main()
        {
            // Define the full path for the output PNG file.
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "PatchVI_A4_Landscape.png");

            // Initialize the barcode generator with PatchCode symbology and the desired text.
            using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch VI"))
            {
                // Set the patch code format to A4 landscape orientation.
                generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.A4_LANDSCAPE;

                // Hide the human‑readable code text from the generated image.
                generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

                // Save the generated barcode as a PNG image to the specified path.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Output the location of the saved barcode image.
            Console.WriteLine($"Patch VI barcode saved to: {outputPath}");
        }
    }
}