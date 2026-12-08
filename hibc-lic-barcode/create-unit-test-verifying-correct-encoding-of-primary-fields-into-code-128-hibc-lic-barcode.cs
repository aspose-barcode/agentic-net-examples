// Title: Unit test for encoding primary fields in a Code 128 HIBC LIC barcode
// Description: Demonstrates how to generate a HIBC LIC barcode with primary data, decode it, and verify that the encoded fields match the expected values.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation and recognition category. It showcases the use of ComplexBarcodeGenerator, HIBCLICPrimaryDataCodetext, and BarCodeReader to work with HIBC Code 128 LIC symbology, a common requirement for healthcare and logistics labeling. Developers often need unit‑testable code that validates correct encoding of product identifiers, labeler codes, and unit‑of‑measure IDs.
// Prompt: Create a unit test verifying correct encoding of primary fields into a Code 128 HIBC LIC barcode.
// Tags: barcode symbology, encoding, code128, hibc, lic, unit test, aspose.barcode, generation, recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a HIBC LIC barcode with primary data,
/// reads it back, and validates that the encoded fields are correct.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that performs the generation, decoding, validation, and cleanup.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a temporary folder and file path for the barcode image.
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "HIBCLICTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "primary.png");

        // --------------------------------------------------------------------
        // Define the expected primary data that will be encoded into the barcode.
        // --------------------------------------------------------------------
        string expectedProductNumber = "12345";
        string expectedLabelerCode = "A999";
        int expectedUnitOfMeasureId = 1;

        // --------------------------------------------------------------------
        // Build the primary data codetext object for HIBC LIC.
        // --------------------------------------------------------------------
        HIBCLICPrimaryDataCodetext primaryCodetext = new HIBCLICPrimaryDataCodetext
        {
            BarcodeType = EncodeTypes.HIBCCode128LIC,
            Data = new PrimaryData
            {
                ProductOrCatalogNumber = expectedProductNumber,
                LabelerIdentificationCode = expectedLabelerCode,
                UnitOfMeasureID = expectedUnitOfMeasureId
            }
        };

        // --------------------------------------------------------------------
        // Generate the barcode image and save it as PNG.
        // --------------------------------------------------------------------
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(primaryCodetext))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 10;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Decode the saved barcode and verify that the primary fields match.
        // --------------------------------------------------------------------
        bool testPassed = false;
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.HIBCCode128LIC))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                HIBCLICComplexCodetext decoded = ComplexCodetextReader.TryDecodeHIBCLIC(result.CodeText);
                HIBCLICPrimaryDataCodetext decodedPrimary = decoded as HIBCLICPrimaryDataCodetext;

                if (decodedPrimary != null &&
                    decodedPrimary.Data.ProductOrCatalogNumber == expectedProductNumber &&
                    decodedPrimary.Data.LabelerIdentificationCode == expectedLabelerCode &&
                    decodedPrimary.Data.UnitOfMeasureID == expectedUnitOfMeasureId)
                {
                    testPassed = true;
                }

                break; // Only need the first result.
            }
        }

        // --------------------------------------------------------------------
        // Output the test result.
        // --------------------------------------------------------------------
        if (testPassed)
        {
            Console.WriteLine("Test Passed: Primary fields encoded and decoded correctly.");
        }
        else
        {
            Console.WriteLine("Test Failed: Primary fields mismatch or barcode not read.");
        }

        // --------------------------------------------------------------------
        // Clean up temporary files and directories.
        // --------------------------------------------------------------------
        try
        {
            if (File.Exists(imagePath))
                File.Delete(imagePath);
            if (Directory.Exists(tempFolder))
                Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignoring any cleanup errors.
        }
    }
}