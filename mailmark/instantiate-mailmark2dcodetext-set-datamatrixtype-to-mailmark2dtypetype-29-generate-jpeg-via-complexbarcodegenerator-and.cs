// Title: Generate Mailmark 2D Type 29 Barcode and Save as JPEG
// Description: Demonstrates creating a Mailmark 2D barcode using Aspose.BarCode, configuring it for Type 29, and saving the result as a JPEG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, showcasing how to work with postal symbologies such as Mailmark. It uses the Mailmark2DCodetext and ComplexBarcodeGenerator classes to build a DataMatrix‑based Mailmark, a common requirement for mail sorting and tracking systems. Developers often need to generate these barcodes programmatically, customize dimensions, and export them to standard image formats like JPEG.
// Prompt: Instantiate Mailmark2DCodetext, set DataMatrixType to Mailmark2DType.Type_29, generate JPEG via ComplexBarcodeGenerator, and save file. Supply complete valid synthetic Mailmark fields and fitting customer data.
// Tags: barcode, mailmark, datamatrix, jpeg, complexbarcode, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Mailmark 2D barcode of Type 29 and saves it as a JPEG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Builds a synthetic Mailmark 2D code, configures the generator,
    /// and writes the resulting image to disk.
    /// </summary>
    static void Main()
    {
        // Define synthetic Mailmark 2D fields required for barcode generation
        var mailmark2D = new Mailmark2DCodetext
        {
            UPUCountryID = "JGB ",
            InformationTypeID = "0",
            VersionID = "1",
            Class = "1",
            RTSFlag = "0",
            SupplyChainID = 384224,
            ItemID = 16563762,
            DestinationPostCodeAndDPS = "EF61AH8T ",
            CustomerContent = "CUST01",
            CustomerContentEncodeMode = DataMatrixEncodeMode.C40,
            DataMatrixType = Mailmark2DType.Type_29
        };

        // Determine the output file path in the current working directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "Mailmark2D_Type29.jpg");

        // Create a ComplexBarcodeGenerator with the Mailmark data and configure visual parameters
        using (var generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            // Set the X dimension (module size) to 4 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a JPEG image
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"Mailmark 2D barcode saved to: {outputPath}");
    }
}