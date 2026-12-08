// Title: Generate HIBC QR LIC Secondary Barcode PNG
// Description: Demonstrates how to create a HIBC QR LIC secondary barcode image using Aspose.BarCode's ComplexBarcodeGenerator, including secondary data such as expiry date, quantity, lot number, serial number, and manufacturing date.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of ComplexBarcodeGenerator, HIBCLICSecondaryAndAdditionalDataCodetext, and SecondaryAndAdditionalData classes to produce HIBC QR LIC barcodes commonly required in healthcare and pharmaceutical labeling. Developers often need to embed secondary product information in a machine‑readable format for compliance and traceability.
// Prompt: Generate a HIBC LIC secondary PNG from valid supplied secondary data with Data.DateOfManufacture set to a valid date, using ComplexBarcodeGenerator.
// Tags: hibc, lic, secondary, png, complexbarcode, generation, aspnet

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that generates a HIBC QR LIC secondary barcode image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define output directory in the temporary folder and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "HIBCLICExample");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PNG image
        string outputPath = Path.Combine(outputDir, "HIBCLICSecondary.png");

        // Create codetext object for HIBC QR LIC secondary and additional data
        var complexCodetext = new HIBCLICSecondaryAndAdditionalDataCodetext
        {
            BarcodeType = EncodeTypes.HIBCQRLIC,
            LinkCharacter = '+'
        };

        // Populate secondary data fields
        var secondaryData = new SecondaryAndAdditionalData
        {
            ExpiryDate = DateTime.Now,
            ExpiryDateFormat = HIBCLICDateFormat.MMDDYY,
            Quantity = 30,
            LotNumber = "LOT123",
            SerialNumber = "SERIAL123",
            DateOfManufacture = DateTime.Now
        };

        // Assign secondary data to the codetext
        complexCodetext.Data = secondaryData;

        // Generate the barcode using ComplexBarcodeGenerator
        using (var generator = new ComplexBarcodeGenerator(complexCodetext))
        {
            // Set X-dimension (module width) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            // Save the barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved
        Console.WriteLine($"HIBC LIC secondary barcode saved to: {outputPath}");
    }
}