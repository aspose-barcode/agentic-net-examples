// Title: Generate HIBC QR LIC Secondary Barcode PNG with Expiry Date
// Description: Demonstrates creating a secondary HIBC QR LIC barcode image in PNG format, including a valid expiry date and lot information.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It shows how to use the ComplexBarcodeGenerator with HIBCLICSecondaryAndAdditionalDataCodetext to produce HIBC QR LIC barcodes, a common requirement in healthcare and pharmaceutical labeling for tracking product lot, quantity, and expiration. Developers often need to set expiry dates, lot numbers, and output the barcode as an image using the Aspose.BarCode API.
// Prompt: Generate a secondary HIBC LIC PNG with a valid expiry date and HIBCLICDateFormat.YYMMDD.
// Tags: hibc, lic, secondary, expirydate, png, barcode, aspose.barcode, complexbarcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a secondary HIBC QR LIC barcode image with expiry date and lot information.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated PNG image
        string outputPath = Path.Combine(Environment.CurrentDirectory, "HIBCLICSecondary.png");

        // Create a codetext object for a secondary HIBC QR LIC barcode
        HIBCLICSecondaryAndAdditionalDataCodetext complexCodetext = new HIBCLICSecondaryAndAdditionalDataCodetext
        {
            // Set the barcode symbology to HIBC QR LIC
            BarcodeType = EncodeTypes.HIBCQRLIC,
            // Define the link character used between primary and secondary data
            LinkCharacter = '+'
        };

        // Populate secondary data such as expiry date, format, lot number, and quantity
        complexCodetext.Data = new SecondaryAndAdditionalData
        {
            ExpiryDate = DateTime.Today.AddMonths(6),          // Set expiry date six months from today
            ExpiryDateFormat = HIBCLICDateFormat.YYMMDD,      // Use YYMMDD format for the expiry date
            LotNumber = "LOT123",                             // Example lot number
            Quantity = 10                                      // Example quantity
        };

        // Generate the barcode image using the complex barcode generator
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(complexCodetext))
        {
            // Adjust the X-dimension (module width) of the barcode in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 5f;
            // Save the generated barcode as a PNG file
            generator.Save(outputPath);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"HIBC LIC secondary barcode saved to: {outputPath}");
    }
}