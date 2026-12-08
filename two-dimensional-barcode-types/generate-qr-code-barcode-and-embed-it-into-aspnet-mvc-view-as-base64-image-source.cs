// Title: Generate QR Code and embed as Base64 image in ASP.NET MVC view
// Description: Demonstrates creating a QR Code barcode with Aspose.BarCode, converting it to a PNG byte array, encoding it to Base64, and showing the HTML snippet for embedding the image in an MVC view.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to produce QR Code images. Typical use cases include generating dynamic QR codes for web applications, embedding them directly into HTML, and avoiding file I/O. Developers often need to render barcodes on the fly and pass them to client-side code as Base64 strings.
// Prompt: Generate QR Code barcode and embed it into an ASP.NET MVC view as base64 image source.
// Tags: qr code, barcode generation, base64, aspnet mvc, png, aspose.barcode, image encoding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a QR Code barcode, converts it to a Base64 PNG string,
/// and displays the HTML markup needed to embed the image in an ASP.NET MVC view.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the QR Code and writes the Base64 string and HTML snippet to the console.
    /// </summary>
    static void Main()
    {
        // Define the text to encode in the QR Code.
        string codeText = "Hello Aspose QR!";

        // Initialize the QR Code generator with the desired symbology and data.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Optional: adjust visual appearance of the QR Code.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;               // Size of a single module (pixel)
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM; // Error correction level

            // Render the barcode to a memory stream in PNG format.
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                byte[] imageBytes = ms.ToArray();               // Get raw PNG bytes
                string base64 = Convert.ToBase64String(imageBytes); // Encode bytes to Base64

                // Output the Base64 string for verification.
                Console.WriteLine("Base64 QR Code image:");
                Console.WriteLine(base64);
                Console.WriteLine();

                // Show the HTML <img> tag that can be placed directly in an MVC view.
                Console.WriteLine("In an ASP.NET MVC view, embed the image like this:");
                Console.WriteLine($"<img src=\"data:image/png;base64,{base64}\" alt=\"QR Code\" />");
            }
        }
    }
}