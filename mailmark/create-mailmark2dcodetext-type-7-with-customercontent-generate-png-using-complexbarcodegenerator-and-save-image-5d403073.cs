// Title: Generate Mailmark 2D Type 7 Barcode with Customer Content and Save as PNG
// Description: Demonstrates creating a Mailmark 2D barcode of Type 7, setting required fields including customer content, and saving the image as a PNG file using Aspose.BarCode's ComplexBarcodeGenerator.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex postal symbologies. It showcases the Mailmark2DCodetext class for constructing Mailmark data, the ComplexBarcodeGenerator for rendering, and BarCodeImageFormat for output. Developers working with logistics, mailing services, or any application that requires UK Mailmark 2D barcodes can use this pattern to generate compliant images.
// Prompt: Create Mailmark2DCodetext Type_7 with CustomerContent, generate PNG using ComplexBarcodeGenerator, and save image file. Supply complete valid synthetic Mailmark fields and fitting customer data.
// Tags: mailmark, 2d barcode, type_7, customercontent, png, complexbarcodegenerator, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a Mailmark 2D Type 7 barcode with customer content
/// and saves it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            if (!Directory.Exists(outputDir))
                Directory.CreateDirectory(outputDir);

            // Define full path for the resulting PNG file
            string outputPath = Path.Combine(outputDir, "Mailmark2D_Type7.png");

            // Create and populate Mailmark2DCodetext with synthetic but valid data
            var mailmark2D = new Mailmark2DCodetext
            {
                UPUCountryID = "JGB ",                 // Country identifier (e.g., United Kingdom)
                InformationTypeID = "0",               // Information type
                VersionID = "1",                       // Version identifier
                Class = "1",                           // Class of service
                SupplyChainID = 384224,                // Supply chain identifier
                ItemID = 16563762,                     // Item identifier
                DestinationPostCodeAndDPS = "EF61AH8T ", // Destination postcode and Delivery Point Suffix
                CustomerContent = "CUST01",            // Custom content supplied by the customer
                DataMatrixType = Mailmark2DType.Type_7 // Specify Mailmark Type 7 (DataMatrix)
            };

            // Generate the barcode image using ComplexBarcodeGenerator
            using (var generator = new ComplexBarcodeGenerator(mailmark2D))
            {
                // Set X-dimension (pixel size) for better readability
                generator.Parameters.Barcode.XDimension.Pixels = 4;

                // Save the generated barcode as a PNG file
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the file was saved
            Console.WriteLine($"Mailmark 2D Type 7 barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}