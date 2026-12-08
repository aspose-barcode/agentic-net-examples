// Title: Generate Mailmark 4-State Barcode and Save as TIFF
// Description: Demonstrates creating a Mailmark 4-state codetext with required fields, configuring format and supply-chain ID, and generating a TIFF image using ComplexBarcodeGenerator.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, showcasing how to work with Mailmark symbology. It uses key API classes such as MailmarkCodetext, ComplexBarcodeGenerator, and BarcodeParameters to build and render barcodes. Typical use cases include preparing postal mailmark barcodes for logistics and mailing systems, where developers need to set mandatory fields and export the result in common image formats.
// Prompt: Create MailmarkCodetext with mandatory fields, set Format to 2 and SupplychainID to 123456, generate TIFF image using ComplexBarcodeGenerator, and save.
// Tags: mailmark, barcode, generation, tiff, complexbarcodegenerator, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Mailmark 4‑state barcode, configures required properties,
/// generates a TIFF image using <see cref="ComplexBarcodeGenerator"/>, and saves it to disk.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Prepares the output folder, builds the Mailmark codetext,
    /// renders the barcode to a TIFF file, and writes the result path to the console.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // Prepare the output directory where the generated image will be saved
        // ------------------------------------------------------------
        string outputDir = Path.Combine(Environment.CurrentDirectory, "output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // ------------------------------------------------------------
        // Create Mailmark 4‑state codetext and populate mandatory fields
        // ------------------------------------------------------------
        MailmarkCodetext mailmarkCode = new MailmarkCodetext();
        mailmarkCode.Format = 2;                     // required format (2 = 4‑state)
        mailmarkCode.VersionID = 1;                  // mandatory version identifier
        mailmarkCode.Class = "0";                    // mandatory class value
        mailmarkCode.SupplychainID = 123456;         // required supply‑chain identifier
        mailmarkCode.DestinationPostCodePlusDPS = "EF61AH8T "; // example destination postcode plus DPS

        // ------------------------------------------------------------
        // Generate the barcode image and save it as a TIFF file
        // ------------------------------------------------------------
        string outputPath = Path.Combine(outputDir, "Mailmark4State.tif");
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmarkCode))
        {
            // Optional: adjust the module (X‑dimension) size for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode to the specified path
            generator.Save(outputPath);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Mailmark barcode saved to: {outputPath}");
    }
}