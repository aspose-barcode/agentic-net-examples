// Title: Generate Secondary HIBC LIC QR Code as PNG with Expiry Date
// Description: Demonstrates creating a secondary HIBC LIC barcode using QR symbology, setting an expiry date in YYMMDD format, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It shows how to use the HIBCLICSecondaryAndAdditionalDataCodetext class with ComplexBarcodeGenerator to produce HIBC LIC secondary barcodes. Developers often need to encode expiry dates, lot numbers, and quantities for healthcare product labeling, and this snippet illustrates typical API usage for such scenarios.
// Prompt: Generate a secondary HIBC LIC PNG with a supplied valid expiry date, YYMMDD expiry format and a valid link character.
// Tags: hibc, lic, secondary, expiry, png, barcode generation, complexbarcode, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that generates a secondary HIBC LIC barcode (QR based) with expiry information
/// and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures its data, and writes the image to a temporary file.
    /// </summary>
    static void Main()
    {
        // Determine a unique temporary file path for the output PNG
        string outputPath = Path.Combine(Path.GetTempPath(), "HIBCLICSecondary_" + Guid.NewGuid().ToString("N") + ".png");

        // Initialize the complex codetext object for a secondary HIBC LIC barcode
        HIBCLICSecondaryAndAdditionalDataCodetext complexCodetext = new HIBCLICSecondaryAndAdditionalDataCodetext
        {
            // Use QR as the underlying symbology for the HIBC LIC barcode
            BarcodeType = EncodeTypes.HIBCQRLIC,
            // Set a valid link character required by the HIBC specification
            LinkCharacter = '+'
        };

        // Populate the secondary data fields required for the barcode
        complexCodetext.Data = new SecondaryAndAdditionalData
        {
            // Set an expiry date six months from now
            ExpiryDate = DateTime.Now.AddMonths(6),
            // Specify the expiry date format as YYMMDD
            ExpiryDateFormat = HIBCLICDateFormat.YYMMDD,
            // Example quantity and lot number values
            Quantity = 100,
            LotNumber = "LOT123"
            // SerialNumber is optional when LotNumber is provided
        };

        // Generate the barcode image using the configured complex codetext
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(complexCodetext))
        {
            // Adjust the X-dimension (module size) for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 10f;
            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the PNG file was saved
        Console.WriteLine("HIBC LIC secondary barcode saved to: " + outputPath);
    }
}