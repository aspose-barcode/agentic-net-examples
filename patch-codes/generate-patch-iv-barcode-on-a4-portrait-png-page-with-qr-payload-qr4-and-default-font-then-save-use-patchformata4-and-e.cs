// Title: Generate Patch IV barcode on A4 PNG with QR companion
// Description: Demonstrates creating a Patch Code IV barcode on an A4‑sized portrait PNG image, adding a QR payload as extra text, and saving the result.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure PatchCode parameters such as PatchFormat and ExtraBarcodeText. Developers use these APIs to produce high‑density barcodes for document tracking, packaging, or inventory, often combining multiple symbologies on a single image. The example shows typical usage of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes.
// Prompt: Generate Patch IV barcode on an A4 portrait PNG page with QR payload QR4 and default font, then save. Use PatchFormat.A4 and ExtraBarcodeText for the companion QR.
// Tags: patchcode, a4, png, barcode generation, aspose.barcode, extra barcodetext, qr

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a Patch Code IV barcode with an accompanying QR payload and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "PatchCodeIV_A4.png";

        // Initialize the generator for PatchCode symbology with the primary text "Patch IV".
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch IV"))
        {
            // Set the barcode to use the A4 patch format (portrait orientation).
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.A4;

            // Add extra barcode text that will be rendered as a QR code with payload "QR4".
            generator.Parameters.Barcode.PatchCode.ExtraBarcodeText = "QR4";

            // Hide the main code text from the rendered image.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output a confirmation message with the saved file location.
        Console.WriteLine($"Patch IV barcode saved to {outputPath}");
    }
}