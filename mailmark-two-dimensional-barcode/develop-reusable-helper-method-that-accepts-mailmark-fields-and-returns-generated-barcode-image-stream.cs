// Title: Generate Mailmark 2D Barcode and Save as PNG
// Description: Demonstrates creating a Mailmark 2D barcode using Aspose.BarCode, populating its fields, and saving the resulting PNG image to disk.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It shows how to use the Mailmark2DCodetext class together with ComplexBarcodeGenerator to produce Mailmark 2D symbols (a DataMatrix variant). Typical use cases include postal automation, logistics tracking, and secure item identification where Mailmark standards are required. Developers often need to set individual Mailmark fields, choose a DataMatrix type, and export the barcode to common image formats such as PNG.
// Prompt: Develop a reusable helper method that accepts Mailmark fields and returns a generated barcode image stream.
// Tags: mailmark, barcode, 2d, datamatrix, png, aspose.barcode, complexbarcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Mailmark 2D barcode and writes it to a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Populates sample Mailmark fields, creates the barcode,
    /// and saves the resulting image to the current directory.
    /// </summary>
    static void Main()
    {
        // Sample Mailmark 2D fields (values are illustrative)
        string upuCountryID = "JGB ";
        string informationTypeID = "0";
        string versionID = "1";
        string classValue = "1";
        int supplyChainID = 123;
        int itemID = 1234;
        string destinationPostCodeAndDPS = "EF61AH8T ";
        string rtsFlag = "0";
        string returnToSenderPostCode = " QWE2 ";
        string customerContent = "CUSTOM";
        Mailmark2DType dataMatrixType = Mailmark2DType.Type_7;

        // Generate the barcode image as a memory stream
        using (MemoryStream barcodeStream = GenerateMailmark2DBarcode(
            upuCountryID,
            informationTypeID,
            versionID,
            classValue,
            supplyChainID,
            itemID,
            destinationPostCodeAndDPS,
            rtsFlag,
            returnToSenderPostCode,
            customerContent,
            dataMatrixType))
        {
            // Determine output file path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Mailmark2D.png");

            // Write the stream contents to a PNG file
            using (FileStream file = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                barcodeStream.CopyTo(file);
            }

            Console.WriteLine($"Mailmark 2D barcode saved to: {outputPath}");
        }
    }

    /// <summary>
    /// Creates a Mailmark 2D barcode based on the supplied field values and returns the image as a <see cref="MemoryStream"/>.
    /// </summary>
    /// <param name="upuCountryID">UPU country identifier (3 characters, padded with spaces if needed).</param>
    /// <param name="informationTypeID">Information type identifier.</param>
    /// <param name="versionID">Version identifier.</param>
    /// <param name="classValue">Class value.</param>
    /// <param name="supplyChainID">Supply chain identifier.</param>
    /// <param name="itemID">Item identifier.</param>
    /// <param name="destinationPostCodeAndDPS">Destination postcode and delivery point suffix.</param>
    /// <param name="rtsFlag">Return‑to‑sender flag.</param>
    /// <param name="returnToSenderPostCode">Return‑to‑sender postcode.</param>
    /// <param name="customerContent">Custom content field.</param>
    /// <param name="dataMatrixType">Desired DataMatrix type for the Mailmark.</param>
    /// <returns>A memory stream containing the generated PNG image.</returns>
    static MemoryStream GenerateMailmark2DBarcode(
        string upuCountryID,
        string informationTypeID,
        string versionID,
        string classValue,
        int supplyChainID,
        int itemID,
        string destinationPostCodeAndDPS,
        string rtsFlag,
        string returnToSenderPostCode,
        string customerContent,
        Mailmark2DType dataMatrixType)
    {
        // Build the Mailmark 2D codetext object and assign all required fields
        Mailmark2DCodetext mailmark2D = new Mailmark2DCodetext
        {
            UPUCountryID = upuCountryID,
            InformationTypeID = informationTypeID,
            VersionID = versionID,
            Class = classValue,
            SupplyChainID = supplyChainID,
            ItemID = itemID,
            DestinationPostCodeAndDPS = destinationPostCodeAndDPS,
            RTSFlag = rtsFlag,
            ReturnToSenderPostCode = returnToSenderPostCode,
            CustomerContent = customerContent,
            DataMatrixType = dataMatrixType
        };

        // Prepare a memory stream to receive the barcode image
        MemoryStream ms = new MemoryStream();

        // Use ComplexBarcodeGenerator to render the Mailmark barcode
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            // Set X-dimension (module size) to 4 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as PNG into the memory stream
            generator.Save(ms, BarCodeImageFormat.Png);
        }

        // Reset stream position so callers can read from the beginning
        ms.Position = 0;
        return ms;
    }
}