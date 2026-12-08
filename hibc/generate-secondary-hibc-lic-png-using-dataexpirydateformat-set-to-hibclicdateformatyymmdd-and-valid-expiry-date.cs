// Title: Generate secondary HIBC QR LIC barcode PNG with YYMMDD expiry date
// Description: This example creates a secondary HIBC QR LIC barcode, sets lot number and a future expiry date using the YYMMDD format, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode complex barcode generation for HIBC symbologies. It uses the ComplexBarcodeGenerator class together with HIBCLICSecondaryAndAdditionalDataCodetext to encode secondary and additional data such as lot number and expiry date. Typical use cases include pharmaceutical labeling and inventory tracking where HIBC QR LIC barcodes are required. Developers often need to customize dimensions, data formats, and output image types for compliance and integration.
// Prompt: Generate a secondary HIBC LIC PNG using Data.ExpiryDateFormat set to HIBCLICDateFormat.YYMMDD and a valid expiry date.
// Tags: hibc, lic, secondary, barcode, png, generation, complexbarcode, expirydate, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a secondary HIBC QR LIC barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its data, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define output directory in the system's temporary folder
        string outputDir = Path.Combine(Path.GetTempPath(), "HIBCLICExample");
        // Ensure the directory exists
        Directory.CreateDirectory(outputDir);
        // Build the full path for the output PNG file
        string outPath = Path.Combine(outputDir, "HIBCLICSecondary.png");

        // Create a codetext object for secondary and additional data
        var secondaryCodetext = new HIBCLICSecondaryAndAdditionalDataCodetext();
        // Set the barcode type to HIBC QR LIC
        secondaryCodetext.BarcodeType = EncodeTypes.HIBCQRLIC;
        // Define the link character used in the HIBC data string
        secondaryCodetext.LinkCharacter = '+';
        // Initialize the data container for lot number and expiry information
        secondaryCodetext.Data = new SecondaryAndAdditionalData();
        // Assign a lot number
        secondaryCodetext.Data.LotNumber = "LOT123";
        // Set the expiry date to six months from today
        secondaryCodetext.Data.ExpiryDate = DateTime.Today.AddMonths(6);
        // Specify the expiry date format as YYMMDD
        secondaryCodetext.Data.ExpiryDateFormat = HIBCLICDateFormat.YYMMDD;

        // Initialize the complex barcode generator with the configured codetext
        using (var generator = new ComplexBarcodeGenerator(secondaryCodetext))
        {
            // Set the X-dimension (pixel size) for each barcode module
            generator.Parameters.Barcode.XDimension.Pixels = 5f;
            // Save the generated barcode as a PNG file
            generator.Save(outPath);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to {outPath}");
    }
}