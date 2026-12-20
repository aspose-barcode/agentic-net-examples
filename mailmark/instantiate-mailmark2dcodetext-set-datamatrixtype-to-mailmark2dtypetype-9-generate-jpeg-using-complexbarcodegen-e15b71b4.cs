// Title: Generate Mailmark 2D Type 9 Barcode and Save as JPEG
// Description: Demonstrates creating a Mailmark 2D barcode with synthetic data, setting the DataMatrix type to Type_9, and saving the result as a JPEG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, illustrating how to work with Mailmark 2D symbology using the ComplexBarcodeGenerator and Mailmark2DCodetext classes. Typical use cases include postal automation, logistics tracking, and bulk mailing where Mailmark codes encode routing and customer information. Developers often need to configure specific DataMatrix types, adjust image parameters, and export the barcode to common image formats such as JPEG.
// Prompt: Instantiate Mailmark2DCodetext, set DataMatrixType to Mailmark2DType.Type_9, generate JPEG using ComplexBarcodeGenerator, and save file. Supply complete valid synthetic Mailmark fields and fitting customer data.
// Tags: mailmark, datamatrix, barcode generation, jpeg, aspose.barcode, complexbarcode, csharp

using System;
using System.IO;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Mailmark 2D Type 9 barcode and saves it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds synthetic Mailmark data, configures the barcode type, generates the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Prepare synthetic Mailmark 2D data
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
            CustomerContent = "CUST01"
        };

        // Set the Mailmark 2D type to Type_9
        mailmark2D.DataMatrixType = Mailmark2DType.Type_9;

        // Define output file path
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Mailmark2D_Type9.jpg");

        // Generate the barcode and save as JPEG
        using (var generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            // Adjust image resolution (pixels per module)
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode image
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Mailmark 2D barcode saved to: {outputPath}");
    }
}