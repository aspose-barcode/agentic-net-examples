---
name: maxicode
description: C# examples for Maxicode using Aspose.BarCode for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - Maxicode

## Persona

You are a C# developer specializing in barcode generation and recognition using Aspose.BarCode for .NET,
working within the **Maxicode** category.
This folder contains standalone C# examples for Maxicode operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Required Namespaces

- `using System;`
- `using System.IO;`
- `using Aspose.BarCode.Generation;`
- `using Aspose.BarCode.BarCodeRecognition;`

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [after-reading-maxicode-image-use-complexcodetextreadertrydecodemaxicode-to-obtain-object-and-save-its-properties-to-json.cs](./after-reading-maxicode-image-use-complexcodetextreadertrydecodemaxicode-to-obtain-object-and-save-its-properties-to-json.cs) | `ComplexCodetextReader` | After reading a MaxiCode image, use ComplexCodetextReader.TryDecodeMaxiCode to obtain obje... |
| [build-payload-using-maxicodeextcodetextbuilder-add-text-and-ecicodetext-set-encodemode-to-extended-generate-barcode-and.cs](./build-payload-using-maxicodeextcodetextbuilder-add-text-and-ecicodetext-set-encodemode-to-extended-generate-barcode-and.cs) | `BarcodeGenerator` | Build payload using MaxiCodeExtCodetextBuilder, add text and ECICodetext, set EncodeMode t... |
| [configure-maxicodeencodemode-to-binary-provide-20-byte-array-via-setcodetext-generate-barcode-and-save-as-png.cs](./configure-maxicodeencodemode-to-binary-provide-20-byte-array-via-setcodetext-generate-barcode-and-save-as-png.cs) | `BarcodeGenerator` | Configure MaxiCodeEncodeMode to Binary, provide a 20‑byte array via SetCodeText, generate ... |
| [configure-maxicodeencodemode-to-eci-set-eciencoding-to-iso-8859-7-provide-text-with-setcodetext-generate-barcode-and-sav.cs](./configure-maxicodeencodemode-to-eci-set-eciencoding-to-iso-8859-7-provide-text-with-setcodetext-generate-barcode-and-sav.cs) | `BarcodeGenerator` | Configure MaxiCodeEncodeMode to ECI, set ECIEncoding to ISO_8859_7, provide text with SetC... |
| [configure-structured-append-with-maxicodeparametersstructuredappendmodebarcodescount-3-assign-structuredappendmodebarcod.cs](./configure-structured-append-with-maxicodeparametersstructuredappendmodebarcodescount-3-assign-structuredappendmodebarcod.cs) | `MaxiCodeStructuredCodetext`, `BarcodeGenerator` | Configure Structured Append with MaxiCodeParameters.StructuredAppendModeBarcodesCount = 3,... |
| [configure-structured-append-with-maxicodeparametersstructuredappendmodebarcodescount-5-assign-structuredappendmodebarcod.cs](./configure-structured-append-with-maxicodeparametersstructuredappendmodebarcodescount-5-assign-structuredappendmodebarcod.cs) | `MaxiCodeStructuredCodetext`, `BarcodeGenerator` | Configure Structured Append with MaxiCodeParameters.StructuredAppendModeBarcodesCount = 5,... |
| [create-payload-with-text-and-ecicodetext-iso-8859-7-using-maxicodeextcodetextbuilder-set-encodemode-to-extended-generate.cs](./create-payload-with-text-and-ecicodetext-iso-8859-7-using-maxicodeextcodetextbuilder-set-encodemode-to-extended-generate.cs) | `BarcodeGenerator` | Create payload with text and ECICodetext ISO_8859_7 using MaxiCodeExtCodetextBuilder, set ... |
| [create-structured-append-sequence-of-eight-barcodes-assign-structuredappendmodebarcodeid-1-8-generate-each-image-and-sto.cs](./create-structured-append-sequence-of-eight-barcodes-assign-structuredappendmodebarcodeid-1-8-generate-each-image-and-sto.cs) | `BarcodeGenerator` | Create structured append sequence of eight barcodes, assign StructuredAppendModeBarcodeId ... |
| [encode-payload-of-20-bytes-in-binary-mode-generate-maxicode-and-save-image-as-png.cs](./encode-payload-of-20-bytes-in-binary-mode-generate-maxicode-and-save-image-as-png.cs) | `BarcodeGenerator` | Encode a payload of 20 bytes in Binary mode, generate the MaxiCode, and save the image as ... |
| [generate-complex-mode2-barcode-with-maxicodecodetextmode2-set-postalcode-countrycode-servicecategory-second-message-usin.cs](./generate-complex-mode2-barcode-with-maxicodecodetextmode2-set-postalcode-countrycode-servicecategory-second-message-usin.cs) | `ComplexBarcodeGenerator`, `MaxiCodeCodetextMode2`, `BarcodeGenerator` | Generate complex Mode2 barcode with MaxiCodeCodetextMode2 (set PostalCode, CountryCode, Se... |
| [generate-complex-mode3-barcode-with-maxicodecodetextmode3-set-required-fields-using-complexbarcodegenerator-and-save-as.cs](./generate-complex-mode3-barcode-with-maxicodecodetextmode3-set-required-fields-using-complexbarcodegenerator-and-save-as.cs) | `ComplexBarcodeGenerator`, `MaxiCodeCodetextMode3`, `BarcodeGenerator` | Generate complex Mode3 barcode with MaxiCodeCodetextMode3 (set required fields) using Comp... |
| [generate-maxicode-in-mode2-using-format1-separators-gs-rs-eot-in-payload-and-save-image-as-png.cs](./generate-maxicode-in-mode2-using-format1-separators-gs-rs-eot-in-payload-and-save-image-as-png.cs) | `MaxiCodeCodetextMode2`, `BarcodeGenerator` | Generate MaxiCode in Mode2 using Format1 separators (GS, RS, EOT) in payload, and save the... |
| [generate-maxicode-in-mode3-using-format2-separators-gs-rs-eot-in-payload-and-save-image-as-png.cs](./generate-maxicode-in-mode3-using-format2-separators-gs-rs-eot-in-payload-and-save-image-as-png.cs) | `MaxiCodeCodetextMode3`, `BarcodeGenerator` | Generate a MaxiCode in Mode3 using Format2 separators (GS, RS, EOT) in payload, and save i... |
| [generate-maxicode-mode2-png-from-valid-structured-carrier-data-using-maxicodecodetextmode2-and-complexbarcodegenerator-w.cs](./generate-maxicode-mode2-png-from-valid-structured-carrier-data-using-maxicodecodetextmode2-and-complexbarcodegenerator-w.cs) | `ComplexBarcodeGenerator`, `MaxiCodeCodetextMode2`, `MaxiCodeStructuredCodetext`, `BarcodeGenerator` | Generate a MaxiCode Mode2 PNG from valid structured carrier data using MaxiCodeCodetextMod... |
| [generate-maxicode-mode2-png-from-valid-structured-carrier-data-using-maxicodecodetextmode2-and-complexbarcodegenerator.cs](./generate-maxicode-mode2-png-from-valid-structured-carrier-data-using-maxicodecodetextmode2-and-complexbarcodegenerator.cs) | `ComplexBarcodeGenerator`, `MaxiCodeCodetextMode2`, `MaxiCodeStructuredCodetext`, `BarcodeGenerator` | Generate a MaxiCode Mode2 PNG from valid structured carrier data using MaxiCodeCodetextMod... |
| [generate-maxicode-mode2-png-with-valid-carrier-data-structuredappend-count-two-and-barcode-id-one.cs](./generate-maxicode-mode2-png-with-valid-carrier-data-structuredappend-count-two-and-barcode-id-one.cs) | `MaxiCodeCodetextMode2`, `MaxiCodeStructuredCodetext`, `BarcodeGenerator` | Generate a MaxiCode Mode2 PNG with valid carrier data, structured-append count two and bar... |
| [generate-maxicode-mode3-png-from-valid-structured-carrier-data-using-maxicodecodetextmode3-and-complexbarcodegenerator-w.cs](./generate-maxicode-mode3-png-from-valid-structured-carrier-data-using-maxicodecodetextmode3-and-complexbarcodegenerator-w.cs) | `ComplexBarcodeGenerator`, `MaxiCodeCodetextMode3`, `MaxiCodeStructuredCodetext`, `BarcodeGenerator` | Generate a MaxiCode Mode3 PNG from valid structured carrier data using MaxiCodeCodetextMod... |
| [generate-maxicode-mode3-png-from-valid-structured-carrier-data-using-maxicodecodetextmode3-and-complexbarcodegenerator.cs](./generate-maxicode-mode3-png-from-valid-structured-carrier-data-using-maxicodecodetextmode3-and-complexbarcodegenerator.cs) | `ComplexBarcodeGenerator`, `MaxiCodeCodetextMode3`, `MaxiCodeStructuredCodetext`, `BarcodeGenerator` | Generate a MaxiCode Mode3 PNG from valid structured carrier data using MaxiCodeCodetextMod... |
| [generate-maxicode-mode4-png-in-auto-mode-from-ninety-fitting-uppercase-ascii-characters.cs](./generate-maxicode-mode4-png-in-auto-mode-from-ninety-fitting-uppercase-ascii-characters.cs) | `BarcodeGenerator` | Generate a MaxiCode Mode4 PNG in Auto mode from ninety fitting uppercase ASCII characters. |
| [generate-maxicode-with-xdimensionpixels-3-aspectratio-08-in-mode6-and-save-image-as-png.cs](./generate-maxicode-with-xdimensionpixels-3-aspectratio-08-in-mode6-and-save-image-as-png.cs) | `XDimensionMode`, `Unit`, `BarcodeGenerator` | Generate MaxiCode with XDimension.Pixels 3, AspectRatio 0.8 in Mode6, and save the image a... |
| [generate-maxicode-with-xdimensionpixels-6-aspectratio-05-in-mode5-and-save-image-as-png.cs](./generate-maxicode-with-xdimensionpixels-6-aspectratio-05-in-mode5-and-save-image-as-png.cs) | `XDimensionMode`, `Unit`, `BarcodeGenerator` | Generate MaxiCode with XDimension.Pixels 6, AspectRatio 0.5 in Mode5, and save the image a... |
| [generate-mode4-barcode-using-maxicodestandardcodetext-mode-mode4-message-set-with-complexbarcodegenerator-and-save-as-pn.cs](./generate-mode4-barcode-using-maxicodestandardcodetext-mode-mode4-message-set-with-complexbarcodegenerator-and-save-as-pn.cs) | `ComplexBarcodeGenerator`, `BarcodeGenerator` | Generate Mode4 barcode using MaxiCodeStandardCodetext (Mode = Mode4, Message set) with Com... |
| [generate-mode5-barcode-using-maxicodestandardcodetext-mode-mode5-message-set-with-complexbarcodegenerator-and-save-as-pn.cs](./generate-mode5-barcode-using-maxicodestandardcodetext-mode-mode5-message-set-with-complexbarcodegenerator-and-save-as-pn.cs) | `ComplexBarcodeGenerator`, `BarcodeGenerator` | Generate Mode5 barcode using MaxiCodeStandardCodetext (Mode = Mode5, Message set) with Com... |
| [generate-mode6-barcode-using-maxicodestandardcodetext-mode-mode6-message-set-with-complexbarcodegenerator-and-save-as-pn.cs](./generate-mode6-barcode-using-maxicodestandardcodetext-mode-mode6-message-set-with-complexbarcodegenerator-and-save-as-pn.cs) | `ComplexBarcodeGenerator`, `BarcodeGenerator` | Generate Mode6 barcode using MaxiCodeStandardCodetext (Mode = Mode6, Message set) with Com... |
| [leave-maxicodeencodemode-unset-to-use-auto-mode-generate-barcode-and-save-as-png.cs](./leave-maxicodeencodemode-unset-to-use-auto-mode-generate-barcode-and-save-as-png.cs) | `BarcodeGenerator` | Leave MaxiCodeEncodeMode unset to use Auto mode, generate the barcode, and save as PNG. |
| [produce-maxicode-with-aspectratio-set-to-075-in-mode5-and-save-image-as-png.cs](./produce-maxicode-with-aspectratio-set-to-075-in-mode5-and-save-image-as-png.cs) |  | Produce a MaxiCode with AspectRatio set to 0.75 in Mode5 and save the image as PNG. |
| [produce-maxicode-with-aspectratio-set-to-1-default-in-mode4-and-save-image-as-png.cs](./produce-maxicode-with-aspectratio-set-to-1-default-in-mode4-and-save-image-as-png.cs) |  | Produce a MaxiCode with AspectRatio set to 1 (default) in Mode4 and save the image as PNG. |
| [read-maxicode-image-with-barcodereader-set-to-decodetypemaxicode-iterate-results-and-write-codetext-to-text-file.cs](./read-maxicode-image-with-barcodereader-set-to-decodetypemaxicode-iterate-results-and-write-codetext-to-text-file.cs) | `DecodeType`, `BarCodeReader`, `BarCodeResult` | Read a MaxiCode image with BarCodeReader set to DecodeType.MaxiCode, iterate results, and ... |
| [read-supplied-maxicode-mode2-or-mode3-png-decode-it-with-complexcodetextreadertrydecodemaxicode-and-save-carrier-fields.cs](./read-supplied-maxicode-mode2-or-mode3-png-decode-it-with-complexcodetextreadertrydecodemaxicode-and-save-carrier-fields.cs) | `ComplexCodetextReader`, `MaxiCodeCodetextMode2`, `MaxiCodeCodetextMode3` | Read a supplied MaxiCode Mode2 or Mode3 PNG, decode it with ComplexCodetextReader.TryDecod... |
| [reassemble-ascii-text-from-supplied-complete-maxicode-append-sequence-using-its-ordered-segment-ids-and-matching-counts.cs](./reassemble-ascii-text-from-supplied-complete-maxicode-append-sequence-using-its-ordered-segment-ids-and-matching-counts.cs) |  | Reassemble ASCII text from a supplied complete MaxiCode append sequence using its ordered ... |
| [set-maxicodeparametersaspectratio-to-05-generate-barcode-and-save-as-png.cs](./set-maxicodeparametersaspectratio-to-05-generate-barcode-and-save-as-png.cs) | `BarcodeGenerator` | Set MaxiCodeParameters.AspectRatio to 0.5, generate the barcode, and save as PNG. |
| [set-maxicodeparametersmode-to-mode4-and-generate-barcode-image-saving-it-as-png.cs](./set-maxicodeparametersmode-to-mode4-and-generate-barcode-image-saving-it-as-png.cs) | `BarcodeGenerator` | Set MaxiCodeParameters.Mode to Mode4 and generate the barcode image, saving it as PNG. |
| [set-maxicodeparametersmode-to-mode5-and-generate-barcode-image-saving-it-as-png.cs](./set-maxicodeparametersmode-to-mode5-and-generate-barcode-image-saving-it-as-png.cs) | `BarcodeGenerator` | Set MaxiCodeParameters.Mode to Mode5 and generate the barcode image, saving it as PNG. |
| [set-maxicodeparametersmode-to-mode6-and-generate-barcode-image-saving-it-as-png.cs](./set-maxicodeparametersmode-to-mode6-and-generate-barcode-image-saving-it-as-png.cs) | `BarcodeGenerator` | Set MaxiCodeParameters.Mode to Mode6 and generate the barcode image, saving it as PNG. |
| [set-parametersbarcodexdimensionpixels-to-4-generate-barcode-and-save-as-png.cs](./set-parametersbarcodexdimensionpixels-to-4-generate-barcode-and-save-as-png.cs) | `Unit`, `BarcodeGenerator` | Set Parameters.Barcode.XDimension.Pixels to 4, generate the barcode, and save as PNG. |
| [set-parametersbarcodexdimensionpixels-to-8-generate-barcode-and-save-as-png.cs](./set-parametersbarcodexdimensionpixels-to-8-generate-barcode-and-save-as-png.cs) | `Unit`, `BarcodeGenerator` | Set Parameters.Barcode.XDimension.Pixels to 8, generate the barcode, and save as PNG. |

## Category Statistics
- Total examples: 36
- Failed: 0
- Pass rate: 100.0%

## Key API Surface

- `ComplexCodetextReader`
- `BarcodeGenerator`
- `MaxiCodeStructuredCodetext`
- `ComplexBarcodeGenerator`
- `MaxiCodeCodetextMode2`
- `MaxiCodeCodetextMode3`
- `XDimensionMode`
- `Unit`
- `DecodeType`
- `BarCodeReader`

## Failed Tasks

All tasks passed ✅

<!-- AUTOGENERATED:START -->
Updated: 2026-12-09 | Examples: 36
<!-- AUTOGENERATED:END -->
