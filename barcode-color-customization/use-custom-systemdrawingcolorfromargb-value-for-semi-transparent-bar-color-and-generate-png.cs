// Title: Generate a semi‑transparent Code128 barcode PNG using Aspose.BarCode
// Description: Demonstrates how to set a custom semi‑transparent bar color with System.Drawing.Color.FromArgb and save the barcode as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to customize barcode appearance using the BarcodeGenerator class, EncodeTypes enumeration, and BarCodeImageFormat. Typical use cases include branding, visual emphasis, and creating barcodes with specific color requirements for web or print. Developers often need to adjust colors, sizes, and output formats, making this a common reference for barcode rendering scenarios.
// Prompt: Use a custom System.Drawing.Color.FromArgb value for semi‑transparent bar color and generate PNG.
// Tags: barcode symbology, generation, png, color, aspose.barcode, aspose.drawing

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

namespace BarcodeColorExample
{
    /// <summary>
    /// Provides an example that creates a Code128 barcode with a semi‑transparent bar color and saves it as a PNG file.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point of the example. Generates the barcode, applies a custom ARGB color, and writes the output path to the console.
        /// </summary>
        static void Main()
        {
            // Define the output file name.
            string outputPath = "semiTransparentBarcode.png";

            // Create a BarcodeGenerator for Code128 with the desired text.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
            {
                // Set the bar color to a semi‑transparent red (alpha 128, red 255, green 0, blue 0).
                generator.Parameters.Barcode.BarColor = Color.FromArgb(128, 255, 0, 0);

                // Save the generated barcode as a PNG image.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the barcode image was saved.
            Console.WriteLine($"Barcode saved to {outputPath}");
        }
    }
}