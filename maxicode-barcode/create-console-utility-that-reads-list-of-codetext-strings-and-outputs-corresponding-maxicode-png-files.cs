// Title: Generate MaxiCode barcodes from a list of strings
// Description: Demonstrates how to create MaxiCode PNG images using Aspose.BarCode by processing command‑line arguments or a default set of code texts.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on the MaxiCode symbology. It showcases the BarcodeGenerator class with EncodeTypes.MaxiCode, configuring visual parameters, and saving images in PNG format. Developers working with 2‑D barcodes can use this pattern to batch‑process multiple code texts for shipping, tracking, or inventory applications.
// Prompt: Create a console utility that reads a list of codetext strings and outputs corresponding MaxiCode PNG files.
// Tags: maxicode, barcode generation, png output, aspose.barcode, console utility

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Console utility that generates MaxiCode PNG files from a collection of code texts.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a PNG image for each provided code text using the MaxiCode symbology.
    /// </summary>
    /// <param name="args">Optional command‑line arguments representing code texts.</param>
    static void Main(string[] args)
    {
        // Determine and ensure the output directory exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "MaxiCodeOutput");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Resolve the list of code texts: use command‑line arguments if supplied, otherwise fall back to a default array
        string[] codeTexts;
        if (args != null && args.Length > 0)
        {
            codeTexts = args;
        }
        else
        {
            codeTexts = new string[]
            {
                "Sample1",
                "Hello World",
                "1234567890",
                "Åspóse.Barcóde©",
                "MaxiCode Test"
            };
        }

        // Iterate over each code text and generate the corresponding MaxiCode image
        for (int i = 0; i < codeTexts.Length; i++)
        {
            string codetext = codeTexts[i];
            string filePath = Path.Combine(outputDir, $"MaxiCode_{i + 1}.png");

            try
            {
                // Initialize the barcode generator for MaxiCode with the current code text
                using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codetext))
                {
                    // Optional visual tweaks: set module size and display text
                    generator.Parameters.Barcode.XDimension.Pixels = 15f;
                    generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = $"Code {i + 1}";

                    // Save the generated barcode as a PNG file
                    generator.Save(filePath, BarCodeImageFormat.Png);
                }

                Console.WriteLine($"Generated: {filePath}");
            }
            catch (Exception ex)
            {
                // Report any errors that occur during barcode generation
                Console.WriteLine($"Failed to generate barcode for \"{codetext}\": {ex.Message}");
            }
        }
    }
}