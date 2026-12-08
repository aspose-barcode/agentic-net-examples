// Title: Generate QR Code and embed in Razor page using ASP.NET Core image tag helper
// Description: Demonstrates how to create a QR Code barcode with Aspose.BarCode, save it as a PNG file, and reference it from a Razor view using an <img> tag helper.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It shows the use of BarcodeGenerator with EncodeTypes.QR, configuring XDimension, and saving to common image formats. Developers building web applications often need to generate barcodes on the server and display them in Razor pages, making this pattern a typical solution for QR code integration in ASP.NET Core projects.
// Prompt: Generate QR Code barcode and embed it into a Razor page using image tag helper.
// Tags: qr code, barcode generation, png, aspnet core, razor, image tag helper, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Console application that generates a QR Code image and outputs a Razor snippet
/// referencing the image via an <img> tag helper. The generated image can be used
/// directly in ASP.NET Core Razor pages.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the program. Generates the QR Code, saves it as PNG,
    /// and writes an <img> tag snippet that points to the saved image.
    /// </summary>
    static void Main()
    {
        // Define a temporary folder to store the generated barcode image.
        string outputFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputFolder);

        // Full file system path for the PNG image.
        string imagePath = Path.Combine(outputFolder, "qr.png");
        // Text to encode in the QR Code.
        string codeText = "https://example.com";

        // Create a BarcodeGenerator for QR encoding and configure its parameters.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Optional: set the module (pixel) size of the QR Code.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            // Save the generated barcode as a PNG file.
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Build a relative virtual path that can be used in a Razor view.
        string relativePath = $"~/AsposeBarcodeDemo/qr.png";

        // Output the Razor <img> tag snippet that references the generated QR Code image.
        Console.WriteLine("<img src=\"" + relativePath + "\" alt=\"QR Code\" />");
    }
}