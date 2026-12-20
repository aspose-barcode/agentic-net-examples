// Title: Generate Mailmark 2D Type 9 Barcode and Save as PNG
// Description: Creates a Mailmark 2D barcode of type 9 with synthetic data, sets the X‑dimension to 4 pixels, and saves the image as a PNG file.
// Category-Description: This example demonstrates how to generate complex 2‑D barcodes using Aspose.BarCode. It focuses on the Mailmark 2D symbology, utilizing the Mailmark2DCodetext class to define barcode fields and the ComplexBarcodeGenerator to render the image. Typical use cases include postal automation, tracking, and secure document encoding where developers need to produce Mailmark barcodes with custom data.
// Prompt: Create Mailmark2DCodetext Type_9, set XDimension.Pixels to 4, generate PNG, and save image. Supply complete valid synthetic Mailmark fields and fitting customer data.
// Tags: mailmark, 2d barcode, type9, xdimension, png, aspose.barcode, complexbarcodegenerator, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates creation of a Mailmark 2D Type 9 barcode, configuration of its properties,
/// and saving the generated image as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Builds a Mailmark2DCodetext with synthetic data,
    /// sets the X‑dimension, generates the barcode, and writes the PNG to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "Mailmark2DType9.png");

        // Populate the Mailmark 2D codetext with required fields.
        Mailmark2DCodetext mailmark2D = new Mailmark2DCodetext
        {
            UPUCountryID = "JGB ",                     // Country identifier (3 characters + space)
            InformationTypeID = "0",                  // Information type identifier
            VersionID = "1",                          // Version of the Mailmark specification
            Class = "1",                               // Class of the Mailmark
            RTSFlag = "0",                             // Return to sender flag
            SupplyChainID = 384224,                    // Synthetic supply‑chain identifier
            ItemID = 16563762,                         // Synthetic item identifier
            DestinationPostCodeAndDPS = "EF61AH8T ",   // Destination postcode and DPS
            CustomerContent = "CUST01",               // Custom customer data
            DataMatrixType = Mailmark2DType.Type_9    // Specify Mailmark type 9
        };

        // Optional: use C40 encoding for the customer content to improve density.
        mailmark2D.CustomerContentEncodeMode = DataMatrixEncodeMode.C40;

        // Create the generator, configure X‑dimension, and save the barcode as PNG.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            // Set the module size to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Render and write the image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Mailmark 2D Type 9 barcode saved to: {outputPath}");
    }
}