// Title: Generate DataMatrix Barcode Using Aspose.BarCode
// Description: Demonstrates parsing a symbology name to an EncodeTypes value, creating a BarcodeGenerator, and saving the DataMatrix barcode as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to dynamically select a barcode symbology via reflection, instantiate a BarcodeGenerator, and export the result to an image file. Key API classes include EncodeTypes, BarcodeGenerator, and BarCodeImageFormat. Typical use cases involve creating barcodes for product labeling, inventory tracking, or document automation, where developers need to programmatically generate various symbologies.
// Prompt: Parse "DataMatrix" with EncodeTypes.Parse, assign to BarcodeGenerator, generate the DataMatrix barcode, and save the image.
// Tags: datamatrix, barcode, generation, png, aspose.barcode, encodetype, reflection

using System;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a DataMatrix barcode image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Parses the symbology name, creates a barcode generator,
    /// and saves the generated DataMatrix barcode as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the symbology name and the text to encode.
        string symbologyName = "DataMatrix";
        string codeText = "SampleDataMatrix";

        // Use reflection to obtain the corresponding EncodeTypes field.
        FieldInfo field = typeof(EncodeTypes).GetField(symbologyName);
        if (field == null)
        {
            Console.WriteLine($"Unknown symbology: {symbologyName}");
            return;
        }

        // Retrieve the BaseEncodeType value from the field.
        BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);
        if (encodeType == null)
        {
            Console.WriteLine($"Failed to obtain encode type for: {symbologyName}");
            return;
        }

        // Specify the output image path.
        string outputPath = "datamatrix.png";

        // Create the barcode generator with the resolved encode type and code text.
        using (BarcodeGenerator generator = new BarcodeGenerator(encodeType, codeText))
        {
            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"DataMatrix barcode saved to {outputPath}");
    }
}