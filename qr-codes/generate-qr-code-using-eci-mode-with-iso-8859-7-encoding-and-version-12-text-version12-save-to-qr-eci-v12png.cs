// Title: Generate QR Code with ECI mode ISO‑8859‑7 and version 12
// Description: Demonstrates creating a QR Code using Aspose.BarCode with ECI encoding ISO_8859_7, setting QR version 12, and saving as PNG.
// Category-Description: This example belongs to the Aspose.BarCode QR code generation category. It shows how to configure QR code parameters such as EncodeMode, ECIEncoding, and Version using the BarcodeGenerator and its Parameters.Barcode.QR properties. Developers often need to generate QR codes with specific character sets or version constraints for compatibility with scanners and standards, making this pattern useful for custom QR code creation in .NET applications.
// Prompt: Generate QR Code using ECI mode with ISO_8859_7 encoding and version 12, text "Version12", save to "qr_eci_v12.png".
// Tags: qr code, eci encoding, iso_8859_7, version12, aspose.barcode, png, generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR code with ECI encoding ISO‑8859‑7 and version 12 using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Creates the QR code and saves it to a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file path
        string outputPath = "qr_eci_v12.png";

        // Initialize the barcode generator for QR type with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Version12"))
        {
            // Set QR code to use ECI (Extended Channel Interpretation) mode
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;

            // Specify the ECI character set (ISO‑8859‑7)
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.ISO_8859_7;

            // Set the QR code version to 12
            generator.Parameters.Barcode.QR.Version = QRVersion.Version12;

            // Save the generated QR code as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output confirmation to the console
        Console.WriteLine($"QR code saved to {outputPath}");
    }
}