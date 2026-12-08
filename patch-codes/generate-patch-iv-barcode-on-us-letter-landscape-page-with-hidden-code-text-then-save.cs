// Title: Generate Patch Code IV barcode on US Letter landscape with hidden code text
// Description: Demonstrates creating a Patch Code IV barcode, configuring the page to US Letter landscape orientation, hiding the human‑readable code text, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.PatchCode. Typical scenarios include embedding barcodes in printable documents, customizing layout (page size, orientation) and visual appearance (code text visibility). Developers often need to generate barcodes for packaging, inventory, or compliance labeling, and this snippet illustrates the essential API calls for such tasks.
// Prompt: Generate Patch IV barcode on a US Letter landscape page with hidden code text , then save.
// Tags: patchcode, barcode, generation, png, us-letter, landscape, hide-code-text, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Patch Code IV barcode on a US Letter landscape page with hidden code text and saving it as a PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its parameters, and writes the image file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "PatchCodeIV.png");

        // Initialize the barcode generator for Patch Code IV with the desired code text
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch IV"))
        {
            // Set the page format to US Letter landscape
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.US_Letter_LANDSCAPE;

            // Hide the human‑readable code text from the generated image
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Patch IV barcode saved to: {outputPath}");
    }
}