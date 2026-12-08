// Title: Generate MaxiCode Mode 3 Barcode and Save as PNG
// Description: Demonstrates creating a MaxiCode Mode 3 barcode using Aspose.BarCode's ComplexBarcodeGenerator and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of ComplexBarcodeGenerator together with MaxiCodeCodetextMode3 to produce shipping‑label style barcodes. Developers working with logistics, parcel tracking, or any scenario requiring MaxiCode symbology can refer to this snippet for setting required fields, adding a secondary message, and exporting the result as an image.
// Prompt: Generate complex Mode3 barcode with MaxiCodeCodetextMode3 (set required fields) using ComplexBarcodeGenerator, and save as PNG.
// Tags: maxicode, mode3, complex barcode, aspnet, aspnet-barcode, png, complexbarcodegenerator, maxicodecodetextmode3

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a MaxiCode Mode 3 barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MaxiCodeMode3StandardSecondMessage.png");

        // Create the MaxiCode codetext for Mode 3 and set the required fields.
        var codetext = new MaxiCodeCodetextMode3
        {
            PostalCode = "B1050",
            CountryCode = 56,
            ServiceCategory = 999
        };

        // Prepare a secondary message that can be embedded in the barcode.
        var secondMessage = new MaxiCodeStandardSecondMessage
        {
            Message = "Second message"
        };

        // Attach the secondary message to the codetext.
        codetext.SecondMessage = secondMessage;

        // Initialize the complex barcode generator with the prepared codetext.
        using (var generator = new ComplexBarcodeGenerator(codetext))
        {
            // Save the generated barcode as a PNG file.
            generator.Save(outputPath);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}