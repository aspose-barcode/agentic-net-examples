// Title: Generate Mailmark 4‑State Barcode and Save as PNG
// Description: Demonstrates creating a Mailmark barcode using Aspose.BarCode, configuring its fields, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on complex barcode types such as Mailmark. It showcases the use of ComplexBarcodeGenerator, MailmarkCodetext, and related parameter settings. Developers working with postal or logistics solutions often need to generate Mailmark barcodes for tracking and routing, making this a typical use case for creating and exporting barcode images.
// Prompt: Create a console application that prompts users for Mailmark fields and saves the resulting barcode as PNG.
// Tags: mailmark, barcode generation, png, aspose.barcode, complexbarcode, console

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating a Mailmark 4‑State barcode using Aspose.BarCode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses optional command‑line arguments for Mailmark fields, generates the barcode, and writes the PNG file.
    /// </summary>
    /// <param name="args">Command‑line arguments: format, versionId, class, supplyChainId, itemId, destinationPostCodePlusDps.</param>
    static void Main(string[] args)
    {
        // Default Mailmark field values
        int format = 4;
        int versionId = 1;
        string classValue = "0";
        int supplyChainId = 384224;
        int itemId = 16563762;
        string destinationPostCodePlusDps = "EF61AH8T ";

        // If command‑line arguments are supplied, override the defaults (expected order:
        // format versionId class supplyChainId itemId destinationPostCodePlusDps)
        if (args.Length >= 6)
        {
            int.TryParse(args[0], out format);
            int.TryParse(args[1], out versionId);
            classValue = args[2];
            int.TryParse(args[3], out supplyChainId);
            int.TryParse(args[4], out itemId);
            destinationPostCodePlusDps = args[5];
        }

        // Ensure the output directory exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Construct the Mailmark codetext with the specified field values
        var mailmark = new MailmarkCodetext
        {
            Format = format,
            VersionID = versionId,
            Class = classValue,
            SupplychainID = supplyChainId,
            ItemID = itemId,
            DestinationPostCodePlusDPS = destinationPostCodePlusDps
        };

        // Define the full path for the generated PNG file
        string outputPath = Path.Combine(outputDir, "Mailmark4State.png");

        try
        {
            // Generate the barcode using the complex barcode generator
            using (var generator = new ComplexBarcodeGenerator(mailmark))
            {
                // Set the X‑dimension (module size) to 4 pixels for better readability
                generator.Parameters.Barcode.XDimension.Pixels = 4f;

                // Save the barcode image as PNG
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            Console.WriteLine($"Mailmark barcode saved to: {outputPath}");
        }
        catch (BarCodeException ex)
        {
            // Handle any errors that occur during barcode generation
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}