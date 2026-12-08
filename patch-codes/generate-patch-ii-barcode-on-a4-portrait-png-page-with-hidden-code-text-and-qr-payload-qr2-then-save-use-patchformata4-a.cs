// Title: Generate Patch Code II barcode on A4 PNG with hidden text and QR payload
// Description: This example creates a Patch Code II barcode on an A4 portrait PNG page, hides the human‑readable code text, and embeds a companion QR code payload.
// Category-Description: Demonstrates Aspose.BarCode generation of Patch Code symbology with additional QR payload using the BarcodeGenerator class. Typical use cases include printing secure barcodes on documents where the main code is concealed and a QR code provides auxiliary data. Developers often work with EncodeTypes, PatchFormat, ExtraBarcodeText, and image output formats when automating barcode creation for reports, labels, or forms.
// Prompt: Generate Patch II barcode on an A4 portrait PNG page with hidden code text and QR payload QR2, then save. Use PatchFormat.A4 and ExtraBarcodeText for the companion QR.
// Tags: patchcode, barcode, generation, png, a4, hiddentext, qr, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Patch Code II barcode on an A4 PNG page,
/// hides the human‑readable text, and adds a companion QR payload.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures its parameters, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "PatchCodeII_A4.png");

        // Initialize the barcode generator for Patch Code II with the primary text.
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch II"))
        {
            // Configure the barcode to use A4 portrait format and attach a QR payload.
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.A4;
            generator.Parameters.Barcode.PatchCode.ExtraBarcodeText = "QR2";

            // Hide the human‑readable code text from the generated image.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Patch Code II barcode saved to: {outputPath}");
    }
}