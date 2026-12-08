// Title: Code 16K barcode generation with custom XDimension and quiet zone scaling
// Description: Demonstrates setting the XDimension to 0.33 mm for a Code 16K barcode and adjusting quiet zone coefficients to observe width changes.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode dimensions, XDimension, and quiet zone scaling using the BarcodeGenerator class. Typical use cases include fine‑tuning barcode size for printing or scanning requirements. Developers often need to control module size and quiet zones to meet standards and layout constraints.
// Prompt: Set XDimension to 0.33 mm for Code 16K generation, verify quiet zone scaling.
// Tags: code16k, xdimension, quietzone, barcode, generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Code 16K barcode with a specific XDimension and varying quiet zone coefficients.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a Code 16K barcode, applies the specified quiet zone coefficient, and returns the image width in pixels.
    /// </summary>
    /// <param name="codeText">The text to encode in the barcode.</param>
    /// <param name="quietCoef">Quiet zone coefficient applied to both left and right sides.</param>
    /// <returns>Width of the generated barcode image in pixels.</returns>
    static int GenerateBarcodeWidth(string codeText, int quietCoef)
    {
        // Create a barcode generator for Code 16K with the provided text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, codeText))
        {
            // Set the module size (XDimension) to 0.33 mm.
            generator.Parameters.Barcode.XDimension.Millimeters = 0.33f;

            // Apply the quiet zone coefficient to both left and right sides.
            generator.Parameters.Barcode.Code16K.QuietZoneLeftCoef = quietCoef;
            generator.Parameters.Barcode.Code16K.QuietZoneRightCoef = quietCoef;

            // Save the barcode to a memory stream in PNG format.
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                ms.Position = 0; // Reset stream position for reading.

                // Load the image from the stream and retrieve its width.
                using (var bitmap = new Bitmap(ms))
                {
                    return bitmap.Width;
                }
            }
        }
    }

    /// <summary>
    /// Entry point. Generates barcode images with different quiet zone coefficients and prints their pixel widths.
    /// </summary>
    static void Main()
    {
        string codeText = "Aspose.Barcode";

        // Generate barcode width with quiet zone coefficient 10.
        int widthQuiet10 = GenerateBarcodeWidth(codeText, 10);
        // Generate barcode width with quiet zone coefficient 20.
        int widthQuiet20 = GenerateBarcodeWidth(codeText, 20);

        // Output the results.
        Console.WriteLine($"Barcode width with quiet zone coefficient 10: {widthQuiet10} pixels");
        Console.WriteLine($"Barcode width with quiet zone coefficient 20: {widthQuiet20} pixels");
    }
}