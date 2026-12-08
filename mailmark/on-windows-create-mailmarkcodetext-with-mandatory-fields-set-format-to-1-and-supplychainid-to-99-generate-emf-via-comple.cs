// Title: Generate Mailmark 4-State barcode and save as EMF
// Description: Demonstrates creating a Mailmark 4‑State codetext with required fields, configuring format and supply‑chain ID, and exporting the barcode to an EMF file using Aspose.BarCode's ComplexBarcodeGenerator.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, showcasing how to work with Mailmark symbology via the MailmarkCodetext class and ComplexBarcodeGenerator. Typical scenarios include printing high‑security mail items or integrating Mailmark barcodes into Windows‑based workflows, where developers need to set specific properties and export to vector formats like EMF. The code also illustrates handling licensing restrictions when using evaluation versions.
// Prompt: On Windows, create MailmarkCodetext with mandatory fields, set Format to 1 and SupplychainID to 99, generate EMF via ComplexBarcodeGenerator, and save file.
// Tags: mailmark, barcode, emf, complexbarcode, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating a Mailmark 4‑State barcode and saving it as an EMF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Prepares output folder, builds Mailmark codetext, generates the barcode, and saves it.
    /// </summary>
    static void Main()
    {
        // Prepare output directory and file path
        string outputDir = Path.Combine(Environment.CurrentDirectory, "Output");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "Mailmark4State.emf");

        // Create Mailmark 4‑State codetext with mandatory fields
        MailmarkCodetext mailmark = new MailmarkCodetext
        {
            Format = 1,                     // requested format
            VersionID = 1,                  // example version
            Class = "0",                    // example class
            SupplychainID = 99,             // requested SupplychainID
            ItemID = 12345678,              // example item ID
            DestinationPostCodePlusDPS = "EF61AH8T " // required valid value
        };

        // Generate barcode using ComplexBarcodeGenerator
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Optional: set module size (pixel dimension of a single barcode element)
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save as EMF, handling evaluation license restriction
            try
            {
                generator.Save(outputPath, BarCodeImageFormat.Emf);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                if (ex.Message != null && ex.Message.Contains("evaluation"))
                {
                    Console.WriteLine("EMF export requires a valid Aspose.BarCode license.");
                }
                else
                {
                    Console.WriteLine($"Error saving barcode: {ex.Message}");
                }
            }
        }
    }
}