// Title: Generate Mailmark 4-State Barcode and Save as PNG
// Description: Demonstrates creating a MailmarkCodetext with required fields, configuring format and supply chain ID, generating a complex barcode, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, showcasing how to use MailmarkCodetext and ComplexBarcodeGenerator to produce postal Mailmark barcodes. It highlights key API classes such as MailmarkCodetext, ComplexBarcodeGenerator, and BarCodeImageFormat, which developers commonly use for creating, customizing, and exporting high‑density barcodes for mailing and logistics applications. Ideal for developers needing to integrate Mailmark barcode creation into .NET solutions.
/// Prompt: Create MailmarkCodetext with mandatory fields, set Format to 1 and SupplychainID to 99, generate PNG via ComplexBarcodeGenerator, and save.
/// Tags: mailmark, barcode, generation, png, complexbarcode, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that generates a Mailmark 4‑State barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a MailmarkCodetext, configures the barcode generator,
    /// and writes the resulting image to the current directory.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Mailmark4State.png");

        // Initialize MailmarkCodetext with mandatory fields.
        var mailmark = new MailmarkCodetext
        {
            // Set the Mailmark format (1 = 4‑State).
            Format = 1,
            // Version identifier (required by the specification).
            VersionID = 1,
            // Class field (0 = standard class).
            Class = "0",
            // Supply chain identifier (example value 99).
            SupplychainID = 99,
            // Item identifier (example value).
            ItemID = 123456,
            // Destination postcode plus DPS (example value with trailing space).
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // Create a ComplexBarcodeGenerator using the Mailmark codetext.
        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Adjust the X‑dimension (module size) to 4 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Mailmark barcode saved to: {outputPath}");
    }
}