// Title: Generate an Extended DotCode barcode with FNC1 and ISO‑8859‑7 ECI
// Description: Demonstrates how to build an extended DotCode barcode that includes an FNC1 identifier and an ISO‑8859‑7 ECI segment, then saves it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DotCode symbology in Extended mode. It showcases the use of DotCodeExtCodetextBuilder, BarcodeGenerator, and related DotCode parameters to create custom layouts. Developers often need to embed application identifiers (FNC1) and character set information (ECI) for interoperability in logistics and data‑matrix‑like scenarios.
// Prompt: Generate an Extended DotCode barcode with FNC1, ECI ISO_8859_7, plain 'H', rows 41, columns 80, and save PNG.
// Tags: dotcode, extended, png, barcodegenerator, dotcodeextcodetextbuilder, aspnet.barcode, eci, fnc1

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an extended DotCode barcode containing an FNC1 identifier
/// and an ISO‑8859‑7 ECI segment, then saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds the extended codetext, configures the generator, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        try
        {
            // ------------------------------------------------------------
            // Build the extended codetext:
            //   - Add the FNC1 format identifier.
            //   - Append an ECI segment for ISO‑8859‑7 encoding with plain text 'H'.
            // ------------------------------------------------------------
            DotCodeExtCodetextBuilder builder = new DotCodeExtCodetextBuilder();
            builder.AddFNC1FormatIdentifier();
            builder.AddECICodetext(ECIEncodings.ISO_8859_7, "H");
            string codetext = builder.GetExtendedCodetext();

            // ------------------------------------------------------------
            // Initialise the barcode generator with DotCode symbology and the
            // extended codetext created above.
            // ------------------------------------------------------------
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, codetext))
            {
                // Configure DotCode specific parameters.
                generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended; // Use Extended mode.
                generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.ISO_8859_7;   // Ensure ECI matches the builder (optional).

                // Define the matrix size: 41 rows by 80 columns.
                generator.Parameters.Barcode.DotCode.Rows = 41;
                generator.Parameters.Barcode.DotCode.Columns = 80;

                // ------------------------------------------------------------
                // Save the generated barcode as a PNG image in the current directory.
                // ------------------------------------------------------------
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeExtended.png");
                generator.Save(outputPath, BarCodeImageFormat.Png);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation or saving.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}