// Title: GS1 Composite Barcode Generation with Mode 0 and Digits-Only 2D Component
// Description: Demonstrates encoding a GS1 Composite barcode where the 2‑dimensional component contains only digits, using Mode 0, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on GS1 Composite barcodes. It shows how to configure the linear and 2D components, set the encoding mode, and control GS1 validation using the GS1CompositeBar settings. Developers working with product identification, logistics, or inventory systems often need to create composite barcodes that combine linear and matrix symbologies while customizing GS1 compliance.
// Prompt: Encode digits only in 2D component using Mode 0 with CodeText "(01)12345678901231|0123456789" and save PNG. Disable GS1CompositeBar.AllowOnlyGS1Encoding for the non-GS1 2D data.
// Tags: gs1 composite barcode, mode 0, digits only, png output, aspnet.barcode, barcode generation, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an entry point to generate a GS1 Composite barcode with specific settings.
/// </summary>
class Program
{
    /// <summary>
    /// Generates the barcode and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1CompositeMode0_Digits.png");

        // Create a BarcodeGenerator for a GS1 Composite barcode with the required CodeText.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|0123456789"))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability.
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the human‑readable text because the composite barcode already encodes the data.
            gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2D component to use CC‑B (Mode 0) which allows digits‑only data.
            gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_B;

            // Set the linear component to GS1‑Code128.
            gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Allow non‑GS1 data in the 2D component by disabling strict GS1 validation.
            gen.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

            // Save the generated barcode as a PNG image.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}