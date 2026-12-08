// Title: Create MaxiCode Mode 3 barcode with structured secondary message and export as JPEG
// Description: This example generates a MaxiCode Mode 3 barcode that includes a structured secondary message and saves the result as a JPEG image file.
// Category-Description: Demonstrates Aspose.BarCode complex barcode generation, specifically creating MaxiCode symbology using the ComplexBarcodeGenerator, MaxiCodeCodetextMode3, and MaxiCodeStructuredSecondMessage classes. Typical scenarios include shipping and logistics labels where MaxiCode encodes address and routing data. Developers often need to customize secondary messages and export the barcode to common image formats such as JPEG.
// Prompt: Create a MaxiCode Mode 3 barcode using a structured secondary message and export the image as JPEG.
// Tags: maxicode, mode3, structured secondary message, barcode generation, jpeg, aspose.barcode, complexbarcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates creating a MaxiCode Mode 3 barcode with a structured secondary message and saving it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "MaxiCodeMode3StructuredSecondMessage.jpg");
        // Ensure the directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        // Prepare MaxiCode codetext for Mode 3
        var maxiCodeCodetext = new MaxiCodeCodetextMode3();
        maxiCodeCodetext.PostalCode = "B1050";
        maxiCodeCodetext.CountryCode = 56;
        maxiCodeCodetext.ServiceCategory = 999;

        // Build structured secondary message (address lines, state, year)
        var secondMessage = new MaxiCodeStructuredSecondMessage();
        secondMessage.Add("634 ALPHA DRIVE");
        secondMessage.Add("PITTSBURGH");
        secondMessage.Add("PA");
        secondMessage.Year = 99;
        maxiCodeCodetext.SecondMessage = secondMessage;

        // Generate the barcode and save as JPEG
        using (var complexGenerator = new ComplexBarcodeGenerator(maxiCodeCodetext))
        {
            complexGenerator.Save(outputPath);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"MaxiCode Mode 3 barcode saved to: {outputPath}");
    }
}