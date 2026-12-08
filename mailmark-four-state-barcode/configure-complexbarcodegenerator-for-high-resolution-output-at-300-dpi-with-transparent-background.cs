// Title: Generate a MaxiCode Complex Barcode with High‑Resolution Transparent PNG
// Description: Demonstrates creating a MaxiCode complex barcode using Aspose.BarCode, configuring 300 DPI resolution and a transparent background, and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the ComplexBarcodeGenerator class together with MaxiCode codetext objects to produce high‑quality images. Developers often need to generate complex symbologies such as MaxiCode for logistics, set image resolution, and apply transparent backgrounds for seamless integration into UI or print workflows.
// Prompt: Configure ComplexBarcodeGenerator for high‑resolution output at 300 DPI with transparent background.
// Tags: maxicode, complex barcode, high resolution, transparent background, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a MaxiCode complex barcode,
/// configures high‑resolution output with a transparent background,
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Builds the codetext, configures the generator,
    /// and writes the barcode image to a temporary file.
    /// </summary>
    static void Main()
    {
        // Create a simple MaxiCode second message payload
        var secondMessage = new MaxiCodeStandardSecondMessage
        {
            Message = "Sample"
        };

        // Assemble the full MaxiCode codetext for mode 2
        var codetext = new MaxiCodeCodetextMode2
        {
            PostalCode = "12345",
            CountryCode = 1,
            ServiceCategory = 0,
            SecondMessage = secondMessage
        };

        // Output the constructed codetext string for verification
        Console.WriteLine("Constructed codetext: " + codetext.GetConstructedCodetext());

        // Initialize the complex barcode generator with the prepared codetext
        using (var generator = new ComplexBarcodeGenerator(codetext))
        {
            // Configure high‑resolution output (300 DPI) and a transparent background
            generator.Parameters.Resolution = 300f;
            generator.Parameters.BackColor = Aspose.Drawing.Color.Transparent;

            // Determine a temporary file path for the PNG image
            string outputPath = Path.Combine(Path.GetTempPath(), "complex_barcode.png");

            // Save the barcode image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
            Console.WriteLine("Barcode saved to: " + outputPath);
        }
    }
}