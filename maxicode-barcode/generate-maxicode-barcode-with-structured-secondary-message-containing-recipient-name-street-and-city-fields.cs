// Title: Generate MaxiCode barcode with structured secondary message
// Description: Demonstrates creating a MaxiCode (Mode 3) barcode that includes a structured secondary message containing recipient name, street, and city.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as MaxiCode. It showcases the use of ComplexBarcodeGenerator, MaxiCodeCodetextMode3, and MaxiCodeStructuredSecondMessage classes to embed additional address information. Developers working with shipping, logistics, or inventory systems often need to generate MaxiCode barcodes with structured messages for automated scanning and data extraction.
// Prompt: Generate a MaxiCode barcode with a structured secondary message containing recipient name, street, and city fields.
// Tags: maxicode, structured message, barcode generation, aspnet, aspose.barcode, complexbarcode, png output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a MaxiCode barcode (Mode 3) with a structured secondary message.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates output folder, builds MaxiCode data, generates the barcode, and saves it as PNG.
    /// </summary>
    static void Main()
    {
        // Prepare the output directory where the barcode image will be saved
        string outputDir = Path.Combine(Environment.CurrentDirectory, "output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define MaxiCode data (Mode 3) and set primary fields
        var maxiCodeCodetext = new MaxiCodeCodetextMode3
        {
            PostalCode = "B1050",          // alphanumeric postal code
            CountryCode = 56,              // example country code
            ServiceCategory = 999          // example service category
        };

        // Build the structured secondary message with recipient details
        var structuredMessage = new MaxiCodeStructuredSecondMessage();
        structuredMessage.Add("John Doe");          // recipient name
        structuredMessage.Add("123 Main Street");  // street
        structuredMessage.Add("Anytown");          // city
        structuredMessage.Year = 99;               // optional year field

        // Attach the secondary message to the MaxiCode codetext
        maxiCodeCodetext.SecondMessage = structuredMessage;

        // Generate the MaxiCode barcode and save it as a PNG file
        string outputPath = Path.Combine(outputDir, "MaxiCodeMode3Structured.png");
        using (var complexGenerator = new ComplexBarcodeGenerator(maxiCodeCodetext))
        {
            complexGenerator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
    }
}