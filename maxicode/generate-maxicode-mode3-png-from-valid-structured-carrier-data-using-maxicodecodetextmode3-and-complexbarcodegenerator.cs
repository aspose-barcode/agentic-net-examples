// Title: Generate MaxiCode Mode 3 PNG with Structured Carrier Data
// Description: This example creates a MaxiCode barcode in Mode 3 using Aspose.BarCode's ComplexBarcodeGenerator and MaxiCodeCodetextMode3, then saves it as a PNG file.
// Category-Description: Demonstrates complex barcode generation with Aspose.BarCode, focusing on MaxiCode symbology. It showcases the use of MaxiCodeCodetextMode3, ComplexBarcodeGenerator, and image formatting options—common tasks for developers needing to embed structured carrier data in shipping labels or logistics applications. This example belongs to the “Complex Barcode Generation” collection, useful for creating high‑density 2‑D barcodes for transport and tracking.
// Prompt: Generate a MaxiCode Mode3 PNG from valid structured carrier data using MaxiCodeCodetextMode3 and ComplexBarcodeGenerator.
// Tags: maxicode, mode3, png, complexbarcode, barcode generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates how to generate a MaxiCode Mode 3 barcode with structured carrier data
/// and save it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures appearance, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the temporary directory.
        string outputPath = Path.Combine(Path.GetTempPath(), "MaxiCodeMode3.png");

        // Build the MaxiCode codetext for Mode 3 with required fields.
        MaxiCodeCodetextMode3 codetext = new MaxiCodeCodetextMode3
        {
            PostalCode = "B1050",
            CountryCode = 56,
            ServiceCategory = 999
        };

        // Add an optional second message to the codetext.
        MaxiCodeStandardSecondMessage secondMessage = new MaxiCodeStandardSecondMessage
        {
            Message = "Second message"
        };
        codetext.SecondMessage = secondMessage;

        // Initialize the complex barcode generator with the prepared codetext.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(codetext))
        {
            // Set barcode and background colors.
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved.
        Console.WriteLine("MaxiCode Mode 3 generated at: " + outputPath);
    }
}