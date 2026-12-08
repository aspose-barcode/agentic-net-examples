// Title: Generate Standard 2‑of‑5 Barcode with 5‑digit Supplement and Custom Dimensions
// Description: Creates a Standard 2‑of‑5 barcode, adds a 5‑digit supplemental code, sets X‑dimension to 3 pixels and supplement gap to 45 pixels, then saves the image as PNG.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Standard2of5. Typical use cases include product labeling, inventory tracking, and retail checkout systems where a main barcode is accompanied by a supplemental numeric code. Developers often need to adjust visual parameters such as XDimension and supplement spacing to meet printing specifications.
// Prompt: Generate a Standard 2‑of‑5 barcode with a 5‑digit supplement, XDimension 3 pixels, gap 45 pixels, and save as PNG.
// Tags: standard2of5, barcode, supplement, png, aspose.barcode, generation, xdimension, gap

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Standard 2‑of‑5 barcode with a supplemental code using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures dimensions, and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file path.
        string outputPath = "Standard2of5_Supplement5.png";

        // Initialize the barcode generator with the Standard 2‑of‑5 symbology and primary data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Standard2of5, "123456"))
        {
            // Set the X‑dimension (module width) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Add a 5‑digit supplemental code.
            generator.Parameters.Barcode.Supplement.SupplementData = "12345";

            // Define the gap between the main barcode and the supplement as 45 pixels.
            generator.Parameters.Barcode.Supplement.SupplementSpace.Pixels = 45f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user that the barcode has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}