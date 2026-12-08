// Title: Generate HIBC LIC Secondary Barcode as PNG
// Description: Creates a secondary HIBC LIC barcode image with expiry date, quantity, and lot number, and saves it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It demonstrates using the HIBCLICSecondaryAndAdditionalDataCodetext class together with ComplexBarcodeGenerator to produce HIBC Code 128 LIC secondary barcodes. Typical use cases include labeling pharmaceutical or medical products where secondary data such as expiry, quantity, and lot are required. Developers often need to configure barcode parameters, set secondary data fields, and export the result to common image formats like PNG.
/// Prompt: Generate a secondary HIBC LIC PNG with expiry date 2025-12-31 in YYMMDD format, quantity 100 and lot "LN001".
/// Tags: hibc, lic, secondary, barcode, png, aspose.barcode, complexbarcode, generation, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating a secondary HIBC LIC barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that builds the barcode data, generates the image, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory with a unique name
        string outputDir = Path.Combine(Path.GetTempPath(), "HIBCLIC_Secondary_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "HIBCLIC_Secondary.png");

        // Create and configure the complex codetext for a secondary HIBC LIC barcode
        HIBCLICSecondaryAndAdditionalDataCodetext complexCodetext = new HIBCLICSecondaryAndAdditionalDataCodetext
        {
            BarcodeType = EncodeTypes.HIBCCode128LIC,
            LinkCharacter = '+'
        };

        // Populate secondary data fields: expiry date, format, quantity, and lot number
        complexCodetext.Data = new SecondaryAndAdditionalData
        {
            ExpiryDate = new DateTime(2025, 12, 31),
            ExpiryDateFormat = HIBCLICDateFormat.YYMMDD,
            Quantity = 100,
            LotNumber = "LN001"
        };

        // Generate the barcode image using ComplexBarcodeGenerator
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(complexCodetext))
        {
            // Set the X-dimension (module width) to 10 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 10;

            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine("HIBC LIC secondary barcode saved to: " + outputPath);
    }
}