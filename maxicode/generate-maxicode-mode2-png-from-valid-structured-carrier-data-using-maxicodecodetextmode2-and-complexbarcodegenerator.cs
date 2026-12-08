// Title: Generate MaxiCode Mode 2 PNG with Structured Carrier Data
// Description: This example creates a MaxiCode Mode 2 barcode using Aspose.BarCode, fills it with valid structured carrier information, and saves the result as a PNG file.
// Category-Description: Demonstrates complex barcode generation with Aspose.BarCode, focusing on MaxiCode symbology. It showcases the use of ComplexBarcodeGenerator, MaxiCodeCodetextMode2, and related parameter settings to produce structured carrier data for shipping and logistics applications. Developers looking to integrate MaxiCode creation into .NET solutions can reference this pattern for typical use cases such as parcel labeling and automated sorting.
// Prompt: Generate a MaxiCode Mode2 PNG from valid structured carrier data using MaxiCodeCodetextMode2 and ComplexBarcodeGenerator.
// Tags: maxicode, mode2, png, complexbarcodegenerator, aspose.barcode, barcode-generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a MaxiCode Mode 2 barcode with structured carrier data and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, builds the MaxiCode payload, generates the barcode, and writes the image file.
    /// </summary>
    static void Main()
    {
        // Determine and create the output folder
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG file
        string outputPath = Path.Combine(outputDir, "MaxiCodeMode2.png");

        // Prepare structured carrier data for MaxiCode Mode 2
        var maxiCodeCodetext = new MaxiCodeCodetextMode2
        {
            PostalCode = "524032140", // 9‑digit US postal code
            CountryCode = 56,         // Numeric ISO country code
            ServiceCategory = 999     // Service category identifier
        };

        // Optional second message (address lines, etc.)
        var secondMessage = new MaxiCodeStructuredSecondMessage();
        secondMessage.Add("634 ALPHA DRIVE");
        secondMessage.Add("PITTSBURGH");
        secondMessage.Add("PA");
        secondMessage.Year = 99; // Two‑digit year
        maxiCodeCodetext.SecondMessage = secondMessage;

        // Generate the MaxiCode barcode using ComplexBarcodeGenerator
        using (var generator = new ComplexBarcodeGenerator(maxiCodeCodetext))
        {
            // Set the MaxiCode mode explicitly to Mode2
            generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode2;

            // Define the size of each module (pixel dimension)
            generator.Parameters.Barcode.XDimension.Pixels = 15f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"MaxiCode Mode2 barcode saved to: {outputPath}");
    }
}