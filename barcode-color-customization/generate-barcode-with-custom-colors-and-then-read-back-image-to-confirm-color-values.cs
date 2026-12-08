// Title: Generate a barcode with custom colors and verify colors via image analysis
// Description: Demonstrates how to create a Code128 barcode with custom background, bar, border, and text colors, save it as PNG, and then read the image to confirm the applied colors.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for customizing visual appearance and BarCodeReader for decoding. Developers often need to brand barcodes with corporate colors or verify visual output in automated pipelines; the key API classes include BarcodeGenerator, BarCodeReader, and related parameter objects.
// Prompt: Generate a barcode with custom colors and then read back the image to confirm color values.
// Tags: barcode symbology, generation, recognition, custom colors, png, aspose.barcode, code128

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a barcode with custom colors, saves it as an image,
/// verifies the colors by sampling pixels, and optionally decodes the barcode text.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes barcode generation, color verification, and decoding.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Define barcode content and output location
        // --------------------------------------------------------------------
        string codeText = "Test123";
        string outputPath = Path.Combine(Path.GetTempPath(), "custom_color_barcode.png");

        // --------------------------------------------------------------------
        // Define custom colors for various barcode elements
        // --------------------------------------------------------------------
        Color backgroundColor = Color.LightGray; // Image background
        Color barColor = Color.Blue;             // Bars (modules)
        Color borderColor = Color.Red;           // Barcode border
        Color textColor = Color.Green;           // Human‑readable text

        // --------------------------------------------------------------------
        // Generate the barcode with the specified colors
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Apply background, bar, border, and text colors
            generator.Parameters.BackColor = backgroundColor;
            generator.Parameters.Barcode.BarColor = barColor;
            generator.Parameters.Border.Color = borderColor;
            generator.Parameters.Barcode.CodeTextParameters.Color = textColor;
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Save the barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Verify the applied colors by sampling pixels from the saved image
        // --------------------------------------------------------------------
        using (var bitmap = new Bitmap(outputPath))
        {
            // Sample the top‑left pixel, which should be the background color
            Color sampledBackground = bitmap.GetPixel(0, 0);
            bool backgroundMatches = sampledBackground.ToArgb() == backgroundColor.ToArgb();

            // Locate the first pixel that differs from the background to sample a bar color
            Color sampledBar = Color.Empty;
            bool barFound = false;
            for (int y = 0; y < bitmap.Height && !barFound; y++)
            {
                for (int x = 0; x < bitmap.Width && !barFound; x++)
                {
                    Color pixel = bitmap.GetPixel(x, y);
                    if (pixel.ToArgb() != sampledBackground.ToArgb())
                    {
                        sampledBar = pixel;
                        barFound = true;
                    }
                }
            }
            bool barMatches = barFound && sampledBar.ToArgb() == barColor.ToArgb();

            // Output verification results to the console
            Console.WriteLine($"Background color matches: {backgroundMatches}");
            Console.WriteLine($"Bar color matches: {barMatches}");
        }

        // --------------------------------------------------------------------
        // Optionally decode the barcode to confirm the encoded text
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(outputPath, DecodeType.Code128))
        {
            var results = reader.ReadBarCodes();
            if (results.Length > 0)
            {
                Console.WriteLine($"Decoded text: {results[0].CodeText}");
            }
            else
            {
                Console.WriteLine("No barcode detected.");
            }
        }
    }
}