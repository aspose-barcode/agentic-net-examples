// Title: Code39 Barcode Generation with Checksum Disabled vs Default
// Description: Demonstrates generating a Code 39 barcode with the checksum explicitly disabled and compares the resulting image to the default generation where the checksum is optional.
// Category-Description: This example belongs to the Aspose.BarCode generation and verification category. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to create PNG images of barcodes. Typical scenarios include creating barcodes for labeling, inventory, and point‑of‑sale systems, as well as validating that optional checksum settings do not alter visual output. Developers often need to ensure consistent rendering when toggling checksum options for symbologies like Code 39.
// Prompt: Validate that disabling checksum for an optional‑checksum barcode like Code 39 does not alter the generated image data.
// Tags: code39, checksum, barcode, image, generation, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that validates disabling the checksum for an optional‑checksum barcode (Code 39) does not affect the generated image.
/// </summary>
class Program
{
    /// <summary>
    /// Generates two Code 39 barcode images—one with the checksum explicitly disabled and one with default settings—and compares their binary data.
    /// </summary>
    static void Main()
    {
        const string codeText = "12345";

        // Generate barcode image with checksum explicitly disabled
        byte[] imageWithoutChecksum;
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39, codeText))
        {
            // Explicitly disable checksum (optional for Code39)
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.No;
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                imageWithoutChecksum = ms.ToArray();
            }
        }

        // Generate barcode image with default settings (checksum disabled by default for optional checksum symbology)
        byte[] imageDefault;
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39, codeText))
        {
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                imageDefault = ms.ToArray();
            }
        }

        // Compare the two images byte‑by‑byte
        bool identical = imageWithoutChecksum.Length == imageDefault.Length;
        if (identical)
        {
            for (int i = 0; i < imageWithoutChecksum.Length; i++)
            {
                if (imageWithoutChecksum[i] != imageDefault[i])
                {
                    identical = false;
                    break;
                }
            }
        }

        // Output the comparison result
        Console.WriteLine(identical
            ? "Images are identical: disabling checksum does not change the output."
            : "Images differ: disabling checksum altered the output.");
    }
}