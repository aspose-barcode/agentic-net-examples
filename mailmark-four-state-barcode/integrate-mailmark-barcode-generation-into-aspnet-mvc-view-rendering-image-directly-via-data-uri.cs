// Title: Generate Mailmark 2D barcode and output as Data URI
// Description: Demonstrates creating a Mailmark barcode using Aspose.BarCode, converting it to a PNG image, and encoding it as a Base64 data URI for direct embedding in an ASP.NET MVC view.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as Mailmark. It showcases the use of ComplexBarcodeGenerator, Mailmark2DCodetext, and image export APIs. Developers often need to generate barcodes server‑side and embed them in web pages without saving files, making data URI output a common requirement.
// Prompt: Integrate Mailmark barcode generation into an ASP.NET MVC view, rendering the image directly via data URI.
// Tags: mailmark, barcode, generation, datauri, png, aspnet mvc, complexbarcode, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates Mailmark 2D barcode generation and conversion to a Base64 data URI.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, encodes it, and writes the data URI to the console.
    /// </summary>
    static void Main()
    {
        // Prepare a Mailmark 2D codetext instance with sample values.
        var mailmark2D = new Mailmark2DCodetext
        {
            UPUCountryID = "JGB ",
            InformationTypeID = "0",
            VersionID = "1",
            Class = "1",
            SupplyChainID = 123,
            ItemID = 1234,
            DestinationPostCodeAndDPS = "EF61AH8T ",
            RTSFlag = "0",
            ReturnToSenderPostCode = " QWE2 ",
            CustomerContent = "CUST01",
            DataMatrixType = Mailmark2DType.Type_7
        };

        // Use a memory stream to hold the generated PNG image.
        using (var ms = new MemoryStream())
        {
            // Create the complex barcode generator for the Mailmark codetext.
            using (var generator = new ComplexBarcodeGenerator(mailmark2D))
            {
                // Set the X-dimension (module size) to 4 pixels for better readability.
                generator.Parameters.Barcode.XDimension.Pixels = 4;

                // Save the barcode image to the memory stream in PNG format.
                generator.Save(ms, BarCodeImageFormat.Png);
            }

            // Reset stream position before reading.
            ms.Position = 0;

            // Convert the image bytes to a Base64 string.
            byte[] imageBytes = ms.ToArray();
            string base64 = Convert.ToBase64String(imageBytes);

            // Build the data URI that can be used directly in an <img> tag.
            string dataUri = $"data:image/png;base64,{base64}";

            // Output the data URI to the console (or capture it for MVC view rendering).
            Console.WriteLine(dataUri);
        }
    }
}