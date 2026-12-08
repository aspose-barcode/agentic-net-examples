// Title: Generate Patch III barcode on US Letter portrait page with hidden code text
// Description: Demonstrates how to create a Patch Code III barcode, hide its human‑readable text, and save it as a PNG image on a US Letter‑sized portrait page.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.PatchCode and PatchFormat settings. Developers commonly need to produce high‑density barcodes for document tracking, printing, or security, and often require control over page size and visibility of the code text. The snippet shows key API classes such as BarcodeGenerator, EncodeTypes, PatchFormat, and CodeLocation.
// Prompt: Generate Patch III barcode on a US Letter portrait page with hidden code text , then save.
// Tags: patchcode, patchcodeiii, barcode generation, png output, aspose.barcode, barcodegenerator, us letter, hidden codetext

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Patch Code III barcode on a US Letter portrait page with hidden code text and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output folder, configures the barcode generator, and saves the image.
    /// </summary>
    static void Main()
    {
        // Prepare the output directory in the temporary folder
        string outputDir = Path.Combine(Path.GetTempPath(), "PatchCodeDemo");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define the full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "PatchCodeIII_USLetter.png");

        // Generate Patch III barcode on US Letter portrait page with hidden code text
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch III"))
        {
            // Set the page format to US Letter portrait
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.US_Letter;

            // Hide the human‑readable code text
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Patch III barcode saved to: {outputPath}");
    }
}