// Title: Generate Mailmark 4-State Barcode and Save as EMF
// Description: Demonstrates creating a Mailmark 4‑state codetext with mandatory fields, generating the barcode via ComplexBarcodeGenerator, and exporting it to an EMF image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the MailmarkCodetext class and ComplexBarcodeGenerator for creating 4‑state Mailmark barcodes, a common requirement in logistics and supply‑chain tracking. Developers often need to configure codetext properties, adjust rendering parameters, and export to vector formats such as EMF for high‑quality printing.
// Prompt: On Windows, create MailmarkCodetext with mandatory fields, set Format to 2 and SupplychainID to 123456, generate EMF via ComplexBarcodeGenerator, and save file.
// Tags: mailmark, barcode, emf, complexbarcode, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates Mailmark 4‑state barcode generation and EMF export using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds the Mailmark codetext, generates the barcode, and saves it as an EMF file.
    /// </summary>
    static void Main()
    {
        // Create Mailmark 4‑state codetext with mandatory fields
        MailmarkCodetext mailmark = new MailmarkCodetext();
        mailmark.Format = 2;                     // required format value
        mailmark.VersionID = 1;                  // example version identifier
        mailmark.Class = "0";                    // example class value
        mailmark.SupplychainID = 123456;         // required supply‑chain identifier
        mailmark.ItemID = 16563762;              // example item identifier
        mailmark.DestinationPostCodePlusDPS = "EF61AH8T "; // verified valid postcode value

        // Generate the barcode using ComplexBarcodeGenerator
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Optional: set module size (pixel dimension of a single barcode element)
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Determine output file path in the current working directory
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Mailmark4State.emf");

            try
            {
                // Save the generated barcode as an EMF image
                generator.Save(outputPath, BarCodeImageFormat.Emf);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Provide a clearer message if the evaluation license limits EMF export
                if (ex.Message.Contains("evaluation"))
                {
                    Console.WriteLine("EMF export requires a valid Aspose.BarCode license.");
                }
                else
                {
                    Console.WriteLine($"Error generating barcode: {ex.Message}");
                }
            }
        }
    }
}