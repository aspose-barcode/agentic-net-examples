// Title: Generate MaxiCode Mode 2 barcode with structured append
// Description: Demonstrates creating a MaxiCode Mode 2 barcode containing carrier data, configuring structured‑append count and ID, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.MaxiCode to produce two‑dimensional barcodes. It shows setting MaxiCode specific parameters such as mode, structured‑append settings, and visual options, which are common tasks when integrating MaxiCode into shipping or logistics applications. Developers looking for code samples on MaxiCode creation, carrier data formatting, and image export will find this pattern useful.
// Prompt: Generate a MaxiCode Mode2 PNG with valid carrier data, structured-append count two and barcode ID one.
// Tags: maxicode, barcode generation, png, aspose.barcode, encode types, structured append

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a MaxiCode Mode 2 barcode with structured‑append settings and saving it as a PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that builds carrier data, configures the barcode generator, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Control characters required by the MaxiCode carrier data format
        string rs = "\u001e";   // Record Separator
        string gs = "\u001d";   // Group Separator
        string eot = "\u0004";  // End Of Transmission

        // Construct carrier data for MaxiCode Mode 2
        // Format: [)>(rs)01(gs)(PostalCode)(gs)(CountryCode)(gs)(ServiceCategory)(gs)(SecondaryMessage)(eot)
        string postalCode = "123456789"; // 9 numeric digits
        string countryCode = "056";
        string serviceCategory = "001";
        string secondaryMessage = "ADDITIONAL DATA";

        // Assemble the full code text using the defined control characters
        string codetext = $"[)>{rs}01{gs}{postalCode}{gs}{countryCode}{gs}{serviceCategory}{gs}{secondaryMessage}{eot}";

        // Determine the output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MaxiCodeMode2.png");

        // Initialize the barcode generator for MaxiCode with the prepared code text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codetext))
        {
            // Set the MaxiCode mode to Mode2 (carrier data mode)
            generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode2;

            // Configure Structured Append: total count = 2, this barcode's ID = 1
            generator.Parameters.Barcode.MaxiCode.StructuredAppendModeBarcodesCount = 2;
            generator.Parameters.Barcode.MaxiCode.StructuredAppendModeBarcodeId = 1;

            // Optional visual settings: increase pixel size and add display text
            generator.Parameters.Barcode.XDimension.Pixels = 15;
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "MaxiCode Mode 2";

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"MaxiCode Mode 2 barcode saved to: {outputPath}");
    }
}