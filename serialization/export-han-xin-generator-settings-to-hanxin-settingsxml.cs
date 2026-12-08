// Title: Export Han Xin barcode generator settings to XML
// Description: Demonstrates how to export the configuration of a Han Xin barcode generator to an XML file, useful for persisting settings.
// Category-Description: This example belongs to the Aspose.BarCode settings management category, illustrating the use of BarcodeGenerator, EncodeTypes, and generator.Parameters to configure a barcode and then export those settings via ExportToXml. Developers often need to save and reuse barcode configurations across applications or environments, and this pattern shows the typical workflow for persisting generator settings.
// Prompt: Export the Han Xin generator settings to "hanxin_settings.xml".
// Tags: hanxin, export, xml, barcodegenerator, parameters

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Han Xin barcode generator,
/// configures specific parameters, and exports the generator settings to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a Han Xin barcode, sets its parameters,
    /// and writes the generator configuration to "hanxin_settings.xml".
    /// </summary>
    static void Main()
    {
        // Initialize a Han Xin barcode generator with sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, "Sample123"))
        {
            // Configure Han Xin specific encoding options.
            generator.Parameters.Barcode.HanXin.EncodeMode = HanXinEncodeMode.Auto;
            generator.Parameters.Barcode.HanXin.Version = HanXinVersion.Version24;
            generator.Parameters.Barcode.HanXin.ErrorLevel = HanXinErrorLevel.L2;

            // Determine the full path for the exported XML file.
            string xmlPath = Path.Combine(Directory.GetCurrentDirectory(), "hanxin_settings.xml");

            // Export the current generator settings to the specified XML file.
            generator.ExportToXml(xmlPath);

            // Inform the user where the settings file has been saved.
            Console.WriteLine($"Han Xin generator settings exported to: {xmlPath}");
        }
    }
}