// Title: Generate DataMatrix barcode with HIBCLIC secondary and additional data
// Description: Demonstrates how to create a HIBCLIC secondary and additional data codetext, set an expiration date, and render a DataMatrix barcode using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, focusing on HIBC (Health Industry Bar Code) symbologies. It showcases the use of ComplexBarcodeGenerator, HIBCLICSecondaryAndAdditionalDataCodetext, and related data classes to encode lot and expiry information in a DataMatrix. Developers working with pharmaceutical or medical labeling often need to embed secondary data such as lot numbers and expiration dates, and this snippet illustrates the typical workflow.
// Prompt: Create a HIBCLICSecondaryAndAdditionalDataCodetext, set expiration date, and generate a DataMatrix barcode.
// Tags: datamatrix, hibc, secondary data, expiration, aspose.barcode, complexbarcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generation of a DataMatrix barcode containing HIBCLIC secondary and additional data.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Prepares secondary data, creates the codetext, generates the barcode, and saves it as PNG.
    /// </summary>
    static void Main()
    {
        // Prepare secondary and additional data (expiry date, format, lot number)
        var secondaryData = new SecondaryAndAdditionalData
        {
            ExpiryDate = DateTime.Now,
            ExpiryDateFormat = HIBCLICDateFormat.MMDDYY,
            LotNumber = "LOT123"
        };

        // Create HIBCLIC secondary and additional data codetext for a DataMatrix barcode
        var complexCodetext = new HIBCLICSecondaryAndAdditionalDataCodetext
        {
            BarcodeType = EncodeTypes.HIBCDataMatrixLIC,
            Data = secondaryData,
            LinkCharacter = '+'
        };

        // Define output file path in the temporary folder
        string outputPath = Path.Combine(Path.GetTempPath(), "HIBCLICSecondaryDataMatrix.png");

        // Generate the barcode using ComplexBarcodeGenerator and save it as PNG
        using (var generator = new ComplexBarcodeGenerator(complexCodetext))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 10; // Set module size
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}