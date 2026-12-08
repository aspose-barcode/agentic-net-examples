// Title: Generate MaxiCode Mode 3 PNG with Structured Carrier Data
// Description: Creates a MaxiCode Mode 3 barcode using structured carrier data and saves it as a PNG image.
// Category-Description: This example demonstrates how to generate complex barcodes with Aspose.BarCode, focusing on MaxiCode Mode 3. It utilizes the ComplexBarcodeGenerator together with MaxiCodeCodetextMode3 to encode structured carrier information, a common requirement in logistics and shipping label creation. Developers working with high‑density 2‑D barcodes can reference this pattern for customizing dimensions, colors, and output formats.
// Prompt: Generate a MaxiCode Mode3 PNG from valid structured carrier data using MaxiCodeCodetextMode3 and ComplexBarcodeGenerator with XDimension 10 pixels.
// Tags: maxicode, mode3, png, barcode generation, aspose.barcode, complexbarcodegenerator, xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generation of a MaxiCode Mode 3 barcode with structured carrier data
/// and saving it as a PNG file using Aspose.BarCode APIs.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Builds the codetext, configures the generator,
    /// and writes the resulting barcode image to disk.
    /// </summary>
    static void Main()
    {
        // Prepare structured carrier data for MaxiCode Mode 3
        var maxiCodeCodetext = new MaxiCodeCodetextMode3
        {
            PostalCode = "B1050",
            CountryCode = 56,
            ServiceCategory = 999,
            SecondMessage = new MaxiCodeStandardSecondMessage
            {
                Message = "Second message"
            }
        };

        // Initialize ComplexBarcodeGenerator with the prepared codetext
        using (var complexGenerator = new ComplexBarcodeGenerator(maxiCodeCodetext))
        {
            // Set the X-dimension (module size) to 10 pixels
            complexGenerator.Parameters.Barcode.XDimension.Pixels = 10f;

            // Optional visual settings
            complexGenerator.Parameters.Barcode.FilledBars = false; // Use outline bars
            complexGenerator.Parameters.Barcode.ThrowExceptionWhenCodeTextIncorrect = false; // Suppress validation errors
            complexGenerator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black; // Bar color
            complexGenerator.Parameters.BackColor = Aspose.Drawing.Color.White; // Background color

            // Define output path and save the barcode as a PNG image
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MaxiCodeMode3.png");
            complexGenerator.Save(outputPath, BarCodeImageFormat.Png);

            Console.WriteLine($"MaxiCode Mode 3 barcode saved to: {outputPath}");
        }
    }
}