// Title: Generate Secondary HIBC LIC Barcode as PNG
// Description: Demonstrates how to create a secondary HIBC Code 128 LIC barcode image with quantity, lot number, and serial number data populated.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It shows how to use the ComplexBarcodeGenerator together with HIBCLICSecondaryAndAdditionalDataCodetext to produce HIBC LIC secondary barcodes, a common requirement in healthcare and logistics for encoding product information. Developers often need to generate PNG images of such barcodes for labeling, printing, or integration into applications.
// Prompt: Generate a secondary HIBC LIC PNG with Data.Quantity, Data.LotNumber and Data.SerialNumber populated from valid supplied data.
// Tags: hibc, lic, secondary, barcode, png, generation, aspose.barcode, complexbarcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Program entry point that generates a secondary HIBC LIC barcode image.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a secondary HIBC LIC barcode with quantity, lot number, and serial number, then saves it as a PNG file.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "HIBCLICSecondary.png");

        // Create a codetext object for a secondary HIBC LIC barcode.
        var secondaryCodetext = new HIBCLICSecondaryAndAdditionalDataCodetext
        {
            BarcodeType = EncodeTypes.HIBCCode128LIC,
            LinkCharacter = '+'
        };

        // Populate the secondary data fields: quantity, lot number, and serial number.
        secondaryCodetext.Data = new SecondaryAndAdditionalData
        {
            Quantity = 30,
            LotNumber = "LOT123",
            SerialNumber = "SERIAL123"
        };

        // Generate the barcode using ComplexBarcodeGenerator and configure image properties.
        using (var generator = new ComplexBarcodeGenerator(secondaryCodetext))
        {
            // Set the X-dimension (module width) to 10 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 10;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"HIBC LIC secondary barcode saved to: {outputPath}");
    }
}