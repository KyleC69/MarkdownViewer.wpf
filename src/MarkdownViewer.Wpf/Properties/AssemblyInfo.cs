// Solution: MarkdownViewer.Wpf
// Project:   MarkdownViewer.Wpf
// File:         AssemblyInfo.cs
// Author: Kyle L. Crowder
// Build Date: 2026/05/02



using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;



[assembly: ThemeInfo(ResourceDictionaryLocation.None, ResourceDictionaryLocation.SourceAssembly)]
[assembly: XmlnsDefinition("http://schemas.markdownviewer.wpf/xaml", "MarkdownViewer.Wpf")]
[assembly: XmlnsDefinition("http://schemas.markdownviewer.wpf/xaml", "MarkdownViewer.Wpf.Controls")]
[assembly: XmlnsPrefix("http://schemas.markdownviewer.wpf/xaml", "markdown")]
[assembly: InternalsVisibleTo("MarkdownViewer.Wpf.Tests")]