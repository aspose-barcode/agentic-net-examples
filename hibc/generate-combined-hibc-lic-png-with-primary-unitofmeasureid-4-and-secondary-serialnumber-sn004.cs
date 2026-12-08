// Title: Generate Combined HIBC LIC Barcode PNG with Primary UnitOfMeasureID and Secondary SerialNumber
// Description: Demonstrates how to create a combined HIBC LIC barcode image (PNG) using Aspose.BarCode, setting the primary UnitOfMeasureID to 4 and the secondary SerialNumber to "SN004".
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of ComplexBarcodeGenerator together with HIBCLICCombinedCodetext, PrimaryData, and SecondaryAndAdditionalData classes to produce HIBC (Health Industry Bar Code) LIC symbols. Typical scenarios include pharmaceutical labeling, medical device tracking, and inventory management where combined primary and secondary data are required.
// Prompt: Generate a combined HIBC LIC PNG with primary UnitOfMeasureID 4 and secondary SerialNumber "SN004".
// Tags: hibc, lic, combined, barcode, png, generation, aspose.barcode, complexbarcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a combined HIBC LIC barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Builds the combined codetext, configures the generator,
    /// and writes the resulting PNG image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "HIBCLICCombined.png");

        // Initialize the combined HIBC LIC codetext object.
        HIBCLICCombinedCodetext combinedCodetext = new HIBCLICCombinedCodetext
        {
            // Specify the barcode symbology type.
            BarcodeType = EncodeTypes.HIBCCode128LIC
        };

        // Populate primary data with a UnitOfMeasureID of 4.
        combinedCodetext.PrimaryData = new PrimaryData
        {
            ProductOrCatalogNumber = "12345",
            LabelerIdentificationCode = "A999",
            UnitOfMeasureID = 4
        };

        // Populate secondary data with the required SerialNumber.
        combinedCodetext.SecondaryAndAdditionalData = new SecondaryAndAdditionalData
        {
            SerialNumber = "SN004"
            // LotNumber is optional when SerialNumber is provided.
        };

        // Create the barcode generator using the combined codetext.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(combinedCodetext))
        {
            // Adjust the X-dimension (module width) for better visual quality.
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            // Save the generated barcode to a memory stream in PNG format.
            using (MemoryStream ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                // Write the PNG bytes to the output file.
                File.WriteAllBytes(outputPath, ms.ToArray());
            }
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Combined HIBC LIC barcode saved to: {outputPath}");
    }
}