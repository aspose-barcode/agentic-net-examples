// Title: Generate Mailmark 2D Type_29 Barcode with Customer Content and Save as PNG
// Description: This example creates a Mailmark 2D Type_29 barcode using synthetic Mailmark fields and custom customer content, then renders it to a PNG file.
// Category-Description: Demonstrates Aspose.BarCode complex barcode generation for postal Mailmark symbology. It uses the Mailmark2DCodetext class to define required Mailmark data, the ComplexBarcodeGenerator to render the barcode, and BarCodeImageFormat for image output. Developers building mailing, tracking, or logistics solutions often need to generate Mailmark barcodes with custom data for integration with postal services.
// Prompt: Create Mailmark2DCodetext Type_29 with CustomerContent, generate PNG using ComplexBarcodeGenerator, and save image. Supply complete valid synthetic Mailmark fields and fitting customer data.
// Tags: mailmark, 2d barcode, type_29, customercontent, png, complexbarcodegenerator, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that generates a Mailmark 2D Type_29 barcode with custom customer content and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds the Mailmark2DCodetext, generates the barcode, and writes the PNG file to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated PNG image
        string outputPath = Path.Combine(Environment.CurrentDirectory, "Mailmark2D_Type29.png");

        // Create a Mailmark2DCodetext instance and populate it with synthetic, valid data
        Mailmark2DCodetext mailmark2D = new Mailmark2DCodetext
        {
            UPUCountryID = "JGB ",                     // Country identifier (3 characters + space)
            InformationTypeID = "0",                  // Information type identifier
            VersionID = "1",                           // Version identifier
            Class = "1",                               // Class identifier
            SupplyChainID = 384224,                    // Supply chain identifier
            ItemID = 16563762,                         // Item identifier
            DestinationPostCodeAndDPS = "EF61AH8T ",   // Destination postcode and DPS
            RTSFlag = "0",                             // Return-to-sender flag
            ReturnToSenderPostCode = " QWE2 ",         // Return-to-sender postcode
            CustomerContent = "CUST01",                // Custom content (max 6 characters)
            CustomerContentEncodeMode = DataMatrixEncodeMode.C40, // Encoding mode for custom content
            DataMatrixType = Mailmark2DType.Type_29    // Specify the Mailmark 2D type
        };

        // Initialize the ComplexBarcodeGenerator with the Mailmark codetext
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            // Set the X-dimension (module size) in pixels for better image resolution
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Render the barcode and save it as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"Mailmark 2D Type_29 barcode saved to: {outputPath}");
    }
}