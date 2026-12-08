// Title: Generate HIBC QR LIC secondary barcode as PNG
// Description: Demonstrates creating a HIBC QR LIC secondary (and additional) data barcode and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It shows how to use ComplexBarcodeGenerator with HIBCLICSecondaryAndAdditionalDataCodetext, configure secondary data fields, and set link characters. Developers working with healthcare barcodes, especially HIBC QR LIC, can learn how to produce secondary barcodes for packaging and labeling.
// Prompt: Generate a HIBC LIC secondary PNG using ComplexBarcodeGenerator with valid secondary data and the LinkCharacter from its supplied matching primary symbol.
// Tags: hibc, lic, secondary, png, complexbarcode, generator, aspnet.barcode, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Entry point for the HIBC QR LIC secondary barcode generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a HIBC QR LIC secondary-and-additional-data barcode and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "HIBCLICSecondary.png");

        // Prepare secondary data required by the HIBC LIC specification.
        SecondaryAndAdditionalData secondaryData = new SecondaryAndAdditionalData
        {
            ExpiryDate = DateTime.Now,
            ExpiryDateFormat = HIBCLICDateFormat.MMDDYY,
            Quantity = 30,
            LotNumber = "LOT123",
            SerialNumber = "SERIAL123",
            DateOfManufacture = DateTime.Now
        };

        // Create the complex codetext object that combines barcode type, data, and link character.
        HIBCLICSecondaryAndAdditionalDataCodetext complexCodetext = new HIBCLICSecondaryAndAdditionalDataCodetext
        {
            BarcodeType = EncodeTypes.HIBCQRLIC,
            Data = secondaryData,
            LinkCharacter = '+'
        };

        // Generate the barcode image using ComplexBarcodeGenerator.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(complexCodetext))
        {
            // Set the X-dimension (module width) to 10 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 10;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"HIBC LIC secondary barcode saved to: {outputPath}");
    }
}