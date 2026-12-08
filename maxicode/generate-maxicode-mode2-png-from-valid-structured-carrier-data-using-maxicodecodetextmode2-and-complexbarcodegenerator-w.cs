// Title: Generate MaxiCode Mode 2 Barcode as PNG
// Description: Creates a MaxiCode Mode 2 barcode using structured carrier data and saves it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It demonstrates how to use MaxiCodeCodetextMode2 with ComplexBarcodeGenerator to produce a MaxiCode symbol, configure parameters such as mode and XDimension, and export the result to a PNG image. Developers working with shipping, logistics, or inventory systems often need to generate MaxiCode barcodes for package tracking and carrier data encoding.
// Prompt: Generate a MaxiCode Mode2 PNG from valid structured carrier data using MaxiCodeCodetextMode2 and ComplexBarcodeGenerator with XDimension 2 pixels.
// Tags: maxicode, barcode generation, png, aspose.barcode, complexbarcodegenerator, xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Demonstrates how to generate a MaxiCode Mode 2 barcode with structured carrier data
/// and save it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        try
        {
            // Determine the output file path in the current working directory.
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MaxiCodeMode2.png");

            // Prepare structured carrier data required for MaxiCode Mode 2.
            var maxiCodeData = new MaxiCodeCodetextMode2
            {
                PostalCode = "524032140", // 9 numeric digits representing the postal code.
                CountryCode = 56,         // Numeric ISO country code.
                ServiceCategory = 999    // Service category identifier.
            };

            // Build the optional second message (address lines, state, and year).
            var secondMessage = new MaxiCodeStructuredSecondMessage();
            secondMessage.Add("634 ALPHA DRIVE");
            secondMessage.Add("PITTSBURGH");
            secondMessage.Add("PA");
            secondMessage.Year = 99;

            // Attach the second message to the MaxiCode data object.
            maxiCodeData.SecondMessage = secondMessage;

            // Initialize the complex barcode generator with the prepared data.
            using (var generator = new ComplexBarcodeGenerator(maxiCodeData))
            {
                // Set the MaxiCode mode explicitly to Mode2.
                generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode2;

                // Configure the X-dimension to 2 pixels for finer bar width.
                generator.Parameters.Barcode.XDimension.Pixels = 2f;

                // Increase the rendering resolution to 300 DPI to ensure the barcode fits well.
                generator.Parameters.Resolution = 300f;

                // Optional settings: disable filled bars and suppress code‑text validation errors.
                generator.Parameters.Barcode.FilledBars = false;
                generator.Parameters.Barcode.ThrowExceptionWhenCodeTextIncorrect = false;

                // Save the generated barcode as a PNG image to the specified path.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the barcode image has been saved.
            Console.WriteLine($"MaxiCode Mode 2 barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}