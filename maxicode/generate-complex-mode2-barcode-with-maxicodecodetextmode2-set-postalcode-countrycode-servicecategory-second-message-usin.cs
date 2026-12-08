// Title: Generate a MaxiCode Mode 2 barcode using ComplexBarcodeGenerator
// Description: Demonstrates how to create a complex MaxiCode Mode 2 barcode with postal code, country code, service category, and a secondary message, then save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of ComplexBarcodeGenerator together with MaxiCodeCodetextMode2 and related classes to encode structured data. Developers working with shipping, logistics, or retail systems often need to produce MaxiCode symbols for package tracking; this snippet illustrates typical setup, parameter customization, and image export.
// Prompt: Generate complex Mode2 barcode with MaxiCodeCodetextMode2 (set PostalCode, CountryCode, ServiceCategory, second message) using ComplexBarcodeGenerator, and save as PNG.
// Tags: maxicode, mode2, complexbarcode, generation, png, aspose.barcode, barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generation of a MaxiCode Mode 2 barcode using Aspose.BarCode's ComplexBarcodeGenerator.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures colors, and writes the PNG file.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MaxiCodeMode2.png");

        // Initialise the MaxiCode codetext for Mode 2 and set the required structured fields.
        MaxiCodeCodetextMode2 codetext = new MaxiCodeCodetextMode2
        {
            PostalCode = "524032140",   // 9‑digit US postal code
            CountryCode = 56,
            ServiceCategory = 999
        };

        // Create an optional unstructured second message and attach it to the codetext.
        MaxiCodeStandardSecondMessage secondMessage = new MaxiCodeStandardSecondMessage
        {
            Message = "Second message"
        };
        codetext.SecondMessage = secondMessage;

        // Use ComplexBarcodeGenerator to render the barcode based on the prepared codetext.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(codetext))
        {
            // Optional: customize foreground (barcode) and background colors.
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file has been saved.
        Console.WriteLine($"MaxiCode Mode 2 barcode saved to: {outputPath}");
    }
}