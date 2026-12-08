// Title: Generate HIBC Code 128 LIC Barcodes with LinkCharacter and UnitOfMeasureID Settings
// Description: Demonstrates how to set the LinkCharacter to 'S' for secondary data and UnitOfMeasureID to 1 for primary data when creating HIBC Code 128 LIC barcodes using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, illustrating the use of ComplexBarcodeGenerator with HIBCLICSecondaryAndAdditionalDataCodetext and HIBCLICPrimaryDataCodetext classes. It shows typical scenarios such as configuring secondary link characters and primary unit of measure identifiers for HIBC Code 128 LIC symbology, which developers often need when creating compliant health industry barcodes.
// Prompt: Set LinkCharacter to 'S' and UnitOfMeasureID to 1 before generating a Code 128 barcode.
// Tags: hibc,code128,lic,secondary data,primary data,linkcharacter,unitofmeasureid,complexbarcode,generation,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates HIBC Code 128 LIC barcodes with specific secondary and primary data settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a secondary barcode with LinkCharacter set to 'S' and a primary barcode with UnitOfMeasureID set to 1.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for output files.
        string outputDir = Path.Combine(Path.GetTempPath(), "HIBCExample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // ------------------------------------------------------------
        // Secondary data example: set LinkCharacter to 'S'
        // ------------------------------------------------------------
        var secondaryData = new SecondaryAndAdditionalData
        {
            LotNumber = "LOT123"
        };

        var secondaryCodetext = new HIBCLICSecondaryAndAdditionalDataCodetext
        {
            BarcodeType = EncodeTypes.HIBCCode128LIC,
            Data = secondaryData,
            LinkCharacter = 'S' // Required link character for secondary data
        };

        // Generate and save the secondary barcode image.
        using (var secondaryGenerator = new ComplexBarcodeGenerator(secondaryCodetext))
        {
            string secondaryPath = Path.Combine(outputDir, "HIBC_Secondary_LinkCharacter_S.png");
            secondaryGenerator.Save(secondaryPath, BarCodeImageFormat.Png);
            Console.WriteLine("Secondary barcode saved to: " + secondaryPath);
        }

        // ------------------------------------------------------------
        // Primary data example: set UnitOfMeasureID to 1
        // ------------------------------------------------------------
        var primaryData = new PrimaryData
        {
            ProductOrCatalogNumber = "12345",
            LabelerIdentificationCode = "A999",
            UnitOfMeasureID = 1 // Set the unit of measure identifier
        };

        var primaryCodetext = new HIBCLICPrimaryDataCodetext
        {
            BarcodeType = EncodeTypes.HIBCCode128LIC,
            Data = primaryData
        };

        // Generate and save the primary barcode image.
        using (var primaryGenerator = new ComplexBarcodeGenerator(primaryCodetext))
        {
            string primaryPath = Path.Combine(outputDir, "HIBC_Primary_UnitOfMeasureID_1.png");
            primaryGenerator.Save(primaryPath, BarCodeImageFormat.Png);
            Console.WriteLine("Primary barcode saved to: " + primaryPath);
        }
    }
}