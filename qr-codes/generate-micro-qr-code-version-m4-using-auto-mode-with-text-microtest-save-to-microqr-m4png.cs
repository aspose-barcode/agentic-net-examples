// Title: Generate Micro QR Code (M4) and save as PNG
// Description: Demonstrates creating a Micro QR Code of version M4 with the text "MicroTest" and saving it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.MicroQR. It shows setting specific QR parameters such as MicroQRVersion, a common requirement for developers needing compact QR codes for limited space applications. Typical use cases include embedding small data payloads in product packaging or mobile apps where image size matters.
// Prompt: Generate Micro QR Code version M4 using Auto mode with text "MicroTest", save to "microqr_m4.png".
// Tags: microqr, qr code, barcode generation, png, aspose.barcode, csharp

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Micro QR Code (version M4) with the text "MicroTest"
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures the Micro QR version,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name
        const string outputPath = "microqr_m4.png";

        // Initialize the barcode generator with Micro QR symbology and the desired text
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.MicroQR, "MicroTest"))
        {
            // Set the Micro QR version to M4 (compact 33x33 modules)
            gen.Parameters.Barcode.QR.MicroQRVersion = MicroQRVersion.M4;

            // Save the generated barcode as a PNG image to the specified path
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Micro QR Code saved to {outputPath}");
    }
}