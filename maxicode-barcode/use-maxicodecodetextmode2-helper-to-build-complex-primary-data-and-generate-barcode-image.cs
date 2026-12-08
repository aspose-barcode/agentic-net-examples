// Title: Generate MaxiCode Mode 2 barcode with structured second message
// Description: Demonstrates building a complex MaxiCode (Mode 2) codetext using the MaxiCodeCodetextMode2 helper and saving the barcode as an image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, showcasing how to use the ComplexBarcodeGenerator with MaxiCodeCodetextMode2. Developers often need to create MaxiCode symbols for shipping and logistics, requiring structured secondary messages and specific postal data. The snippet highlights key classes such as MaxiCodeCodetextMode2, MaxiCodeStructuredSecondMessage, and ComplexBarcodeGenerator, illustrating typical usage patterns for generating and exporting barcode images.
// Prompt: Use the MaxiCodeCodetextMode2 helper to build complex primary data and generate the barcode image.
// Tags: maxicode, mode2, structured second message, complex barcode, image output, aspnet.barcode, complexbarcode generator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates creating a MaxiCode Mode 2 barcode with a structured second message and saving it to a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Builds the codetext, generates the barcode, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define a temporary directory for the output image
        string outputDir = Path.Combine(Path.GetTempPath(), "MaxiCodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG file
        string outputPath = Path.Combine(outputDir, "MaxiCodeMode2StructuredSecondMessage.png");

        // Build complex MaxiCode codetext (Mode 2) with structured second message
        var maxiCodeCodetext = new MaxiCodeCodetextMode2
        {
            PostalCode = "524032140", // Postal code component
            CountryCode = 56,         // Numeric country identifier
            ServiceCategory = 999     // Service category identifier
        };

        // Populate the structured second message (address lines, state, year)
        var secondMessage = new MaxiCodeStructuredSecondMessage();
        secondMessage.Add("634 ALPHA DRIVE");
        secondMessage.Add("PITTSBURGH");
        secondMessage.Add("PA");
        secondMessage.Year = 99;
        maxiCodeCodetext.SecondMessage = secondMessage;

        // Generate the barcode using the complex generator and save it as PNG
        using (var complexGenerator = new ComplexBarcodeGenerator(maxiCodeCodetext))
        {
            complexGenerator.Save(outputPath);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
    }
}