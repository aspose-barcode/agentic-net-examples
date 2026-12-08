// Title: Generate Mailmark 2D Type 7 Barcode and Save as PNG
// Description: Demonstrates creating a Mailmark 2D barcode (Type 7) using Aspose.BarCode, configuring required fields, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, showcasing how to work with the Mailmark2DCodetext class and ComplexBarcodeGenerator to produce postal Mailmark symbols. Typical use cases include logistics, mail sorting, and tracking where a Mailmark 2D DataMatrix is required. Developers often need to set specific Mailmark fields, choose a DataMatrix type, and render the barcode to common image formats such as PNG.
/// Prompt: Instantiate Mailmark2DCodetext, set DataMatrixType to Mailmark2DType.Type_7, generate PNG via ComplexBarcodeGenerator, and save image. Supply complete valid synthetic Mailmark fields and fitting customer data.
/// Tags: barcode, mailmark, datamatrix, png, complexbarcode, aspose.barcode, generation

using System;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Mailmark 2D Type 7 barcode using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds the Mailmark data, creates the barcode, and writes it to a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated PNG image
        string outputPath = "Mailmark2D_Type7.png";

        // Create and populate a Mailmark2DCodetext instance with synthetic but valid data
        var mailmark2D = new Mailmark2DCodetext
        {
            UPUCountryID = "JGB ",
            InformationTypeID = "0",
            VersionID = "1",
            Class = "1",
            SupplyChainID = 384224,
            ItemID = 16563762,
            DestinationPostCodeAndDPS = "EF61AH8T ",
            RTSFlag = "0",
            ReturnToSenderPostCode = " QWE2 ",
            CustomerContent = "CUST01",
            CustomerContentEncodeMode = DataMatrixEncodeMode.C40,
            DataMatrixType = Mailmark2DType.Type_7
        };

        // Initialize the ComplexBarcodeGenerator with the Mailmark codetext
        using (var generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            // Adjust the X-dimension (module size) for better image resolution
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output a confirmation message to the console
        Console.WriteLine($"Mailmark 2D Type 7 barcode saved to {outputPath}");
    }
}