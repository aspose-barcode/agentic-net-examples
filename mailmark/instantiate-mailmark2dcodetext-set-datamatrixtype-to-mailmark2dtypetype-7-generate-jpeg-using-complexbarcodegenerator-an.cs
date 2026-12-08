// Title: Generate Mailmark 2D Type 7 Barcode and Save as JPEG
// Description: Demonstrates how to create a Mailmark 2‑D barcode (Type 7) using Aspose.BarCode, configure its fields, and export the image as a JPEG file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, showcasing the use of Mailmark2DCodetext and ComplexBarcodeGenerator classes. Developers often need to generate postal Mailmark symbols for automated mail processing, requiring precise field population and image output in common formats such as JPEG. The snippet illustrates typical steps: initializing barcode data, setting the DataMatrix type, adjusting rendering parameters, and saving the result.
// Prompt: Instantiate Mailmark2DCodetext, set DataMatrixType to Mailmark2DType.Type_7, generate JPEG using ComplexBarcodeGenerator, and save file. Supply complete valid synthetic Mailmark fields and fitting customer data.
// Tags: mailmark, 2d barcode, datamatrix, jpeg, complexbarcode, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a Mailmark 2D Type 7 barcode and saves it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Prepare output directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define output file path
        string outputPath = Path.Combine(outputDir, "Mailmark2D_Type7.jpg");

        // Create and populate Mailmark2DCodetext with synthetic but valid data
        Mailmark2DCodetext mailmark2D = new Mailmark2DCodetext
        {
            UPUCountryID = "JGB ",
            InformationTypeID = "0",
            VersionID = "1",
            Class = "1",
            SupplyChainID = 384224,
            ItemID = 16563762,
            DestinationPostCodeAndDPS = "EF61AH8T ",
            RTSFlag = "0",
            ReturnToSenderPostCode = "QWE2 ",
            CustomerContent = "CUSTOM"
        };
        // Specify the DataMatrix type for Mailmark (Type 7)
        mailmark2D.DataMatrixType = Mailmark2DType.Type_7;

        // Generate barcode and save as JPEG
        try
        {
            using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark2D))
            {
                // Set X-dimension (pixel size) for better image resolution
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Save(outputPath, BarCodeImageFormat.Jpeg);
            }

            Console.WriteLine($"Mailmark 2D Type 7 barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}