// Title: Generate HIBC QR LIC barcode PNG with ComplexBarcodeGenerator
// Description: This example creates a HIBC QR LIC barcode that includes secondary and additional data, then saves it as a PNG image.
// Category-Description: Demonstrates complex barcode generation using Aspose.BarCode's ComplexBarcodeGenerator for HIBC symbologies. It covers setting EncodeTypes, configuring secondary data fields, adjusting barcode dimensions, and exporting to PNG. Useful for developers needing to embed detailed product information in HIBC QR codes.
// Prompt: Generate a HIBC QR LIC PNG from valid HIBCLICSecondaryAndAdditionalDataCodetext using ComplexBarcodeGenerator.
// Tags: barcode, hibc, qr, lic, complexbarcode, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that generates a HIBC QR LIC barcode with secondary and additional data and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates barcode data, configures the generator, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "HIBCLICSecondary.png");

        // Create a codetext object for HIBC QR LIC with secondary and additional data.
        var complexCodetext = new HIBCLICSecondaryAndAdditionalDataCodetext
        {
            BarcodeType = EncodeTypes.HIBCQRLIC
        };

        // Populate secondary data fields such as expiry date, quantity, lot number, etc.
        var secondary = new SecondaryAndAdditionalData
        {
            ExpiryDate = DateTime.Now,
            ExpiryDateFormat = HIBCLICDateFormat.MMDDYY,
            Quantity = 30,
            LotNumber = "LOT123",
            SerialNumber = "SERIAL123",
            DateOfManufacture = DateTime.Now
        };

        // Assign the secondary data to the codetext and set the link character.
        complexCodetext.Data = secondary;
        complexCodetext.LinkCharacter = 'S';

        // Initialize the complex barcode generator with the prepared codetext.
        using (var generator = new ComplexBarcodeGenerator(complexCodetext))
        {
            // Set the X-dimension (module size) of the barcode in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"HIBC QR LIC barcode saved to: {outputPath}");
    }
}