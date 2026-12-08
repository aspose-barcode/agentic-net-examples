// Title: Generate Mailmark 2D Type 9 Barcode and Save as PNG
// Description: Demonstrates creating a Mailmark 2‑D barcode (type 9) using Aspose.BarCode, populating required fields, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, illustrating how to work with the Mailmark 2D symbology. It showcases the use of Mailmark2DCodetext, ComplexBarcodeGenerator, and BarCodeImageFormat classes to produce postal barcodes for mail sorting and tracking. Developers often need to generate synthetic Mailmark data for testing, integration, or batch processing scenarios.
// Prompt: Instantiate Mailmark2DCodetext, set DataMatrixType to Mailmark2DType.Type_9, generate PNG via ComplexBarcodeGenerator, and save. Supply complete valid synthetic Mailmark fields and fitting customer data.
// Tags: mailmark, datamatrix, barcode, png, aspose.barcode, complexbarcodegenerator

using System;
using System.IO;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Entry point for the Mailmark 2D Type 9 barcode generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a Mailmark 2D Type 9 barcode with synthetic data and saves it as a PNG file.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "Mailmark2D_Type9.png");

        // Create and populate a Mailmark2DCodetext instance with synthetic, valid fields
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
            CustomerContent = "CUSTOM DATA",
            DataMatrixType = Mailmark2DType.Type_9
        };

        // Initialize the generator with the populated Mailmark data
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            // Set the X‑dimension (module size) to 4 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Mailmark 2D Type 9 barcode saved to: {outputPath}");
    }
}