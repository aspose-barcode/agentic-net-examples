// Title: Generate Mailmark 4-state barcode and save as PDF
// Description: Demonstrates creating a MailmarkCodetext with required fields, attempting to set an unsupported format, and exporting the barcode to a PDF using ComplexBarcodeGenerator.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, illustrating how to work with Mailmark symbology via the MailmarkCodetext class and ComplexBarcodeGenerator. Typical use cases include encoding logistics information for mail services and generating printable PDF barcodes. Developers often need to configure barcode parameters, handle format limitations, and save output in various image formats.
// Prompt: Create MailmarkCodetext with mandatory fields, set Format to 2 and SupplychainID to 123456, generate PDF via ComplexBarcodeGenerator, and save.
// Tags: mailmark, barcode, pdf, complexbarcodegenerator, aspnet, csharp, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates creating a Mailmark 4-state barcode and saving it as a PDF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Builds the Mailmark codetext, configures the generator, and writes the PDF.
    /// </summary>
    static void Main()
    {
        // Create Mailmark 4-state codetext with mandatory fields
        MailmarkCodetext mailmark = new MailmarkCodetext();
        mailmark.VersionID = 1;
        mailmark.Class = "0";
        mailmark.SupplychainID = 123456;
        mailmark.ItemID = 16563762;
        mailmark.DestinationPostCodePlusDPS = "EF61AH8T ";

        // Attempt to set Format to 2 (unsupported for Mailmark 4-state)
        try
        {
            mailmark.Format = 2;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Setting Format=2 failed: {ex.Message}");
        }

        // Generate PDF using ComplexBarcodeGenerator
        try
        {
            using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark))
            {
                // Adjust barcode visual parameters
                generator.Parameters.Barcode.XDimension.Pixels = 4;

                // Determine output file path
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Mailmark.pdf");

                // Save the barcode as a PDF document
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Mailmark barcode saved to: {outputPath}");
            }
        }
        catch (BarCodeException ex) when (ex.Message.Contains("evaluation version"))
        {
            Console.WriteLine("Evaluation version restriction: PDF output is limited to Code39 barcodes.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}