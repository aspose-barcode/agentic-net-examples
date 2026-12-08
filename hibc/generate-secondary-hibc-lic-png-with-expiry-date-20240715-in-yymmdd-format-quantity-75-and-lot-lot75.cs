// Title: Generate secondary HIBC LIC barcode PNG with expiry, quantity, and lot
// Description: Demonstrates creating a secondary HIBC LIC barcode image containing expiry date, quantity, and lot number, then saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as HIBC Code 128 LIC. It shows how to use the ComplexBarcodeGenerator with HIBCLICSecondaryAndAdditionalDataCodetext, configure parameters, and output an image. Developers working with healthcare or logistics barcodes often need to embed secondary data like expiration dates, quantities, and lot numbers, and this snippet illustrates the typical workflow.
// Prompt: Generate a secondary HIBC LIC PNG with expiry date 2024-07-15 in YYMMDD format, quantity 75 and lot "LOT75".
// Tags: hibc, lic, secondary, barcode, png, aspose.barcode, complexbarcodegenerator

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode;

/// <summary>
/// Example program that creates a secondary HIBC LIC barcode with additional data
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures its appearance, and writes the PNG file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "HIBCLICSecondary.png");

        // Build the complex codetext containing secondary data (expiry, quantity, lot).
        HIBCLICSecondaryAndAdditionalDataCodetext complexCodetext = new HIBCLICSecondaryAndAdditionalDataCodetext
        {
            BarcodeType = EncodeTypes.HIBCCode128LIC,
            LinkCharacter = '+',
            Data = new SecondaryAndAdditionalData
            {
                ExpiryDate = new DateTime(2024, 7, 15),
                ExpiryDateFormat = HIBCLICDateFormat.YYMMDD,
                Quantity = 75,
                LotNumber = "LOT75"
            }
        };

        // Create the generator for the complex barcode using the prepared codetext.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(complexCodetext))
        {
            // Set the X-dimension (module width) to 10 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            // Render the barcode to a memory stream in PNG format.
            using (MemoryStream ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);

                // Write the PNG bytes to the target file.
                File.WriteAllBytes(outputPath, ms.ToArray());
            }
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"HIBC LIC secondary barcode saved to: {outputPath}");
    }
}