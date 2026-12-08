// Title: Generate MaxiCode Mode 2 barcode with secondary message and save as PNG
// Description: Demonstrates how to create a MaxiCode Mode 2 barcode that includes an unstructured secondary message and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as MaxiCode. It showcases the use of ComplexBarcodeGenerator, MaxiCodeCodetextMode2, and related parameter settings to configure mode, postal code, country code, service category, and secondary message. Developers working with shipping, logistics, or inventory systems often need to generate MaxiCode symbols for package tracking and require control over secondary data fields.
// Prompt: Generate a MaxiCode Mode 2 barcode with an unstructured secondary message and save it as PNG.
// Tags: maxicode, mode2, secondary message, png, aspnet.barcode, complexbarcodegenerator, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a MaxiCode Mode 2 barcode with an unstructured secondary message
/// and saves it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MaxiCodeMode2.png");

        // Build the MaxiCode codetext for Mode 2, including postal code, country code,
        // service category, and an unstructured secondary message
        MaxiCodeCodetextMode2 codetext = new MaxiCodeCodetextMode2
        {
            PostalCode = "524032140", // 9 numeric digits required by MaxiCode
            CountryCode = 56,
            ServiceCategory = 999,
            SecondMessage = new MaxiCodeStandardSecondMessage
            {
                Message = "Unstructured secondary message"
            }
        };

        // Initialize the complex barcode generator with the prepared codetext
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(codetext))
        {
            // Explicitly set the MaxiCode mode to Mode2
            generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode2;

            // Save the generated barcode image as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
    }
}