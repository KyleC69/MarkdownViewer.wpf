// Solution: MarkdownViewer.Wpf
// Project:   MarkdownViewer.Wpf
// File:         MarkdownEngine.cs
// Author: Kyle L. Crowder
// Build Date: 2026/05/02



using System.Collections;
using System.Windows;
using System.Windows.Documents;

using Markdig;
using Markdig.Extensions.AutoIdentifiers;
using Markdig.Syntax;

using MarkdownViewer.Wpf.Controls;





namespace MarkdownViewer.Wpf.Core;





public sealed class MarkdownEngine
{
    private readonly RendererDispatcher dispatcher;
    private readonly MarkdownRendererBuilder builder;
    private readonly MarkdownPipeline pipeline;
    private readonly IReadOnlyList<IPostProcessor> postProcessors;






    public MarkdownEngine(MarkdownPipeline pipeline, RendererDispatcher dispatcher) : this(pipeline, dispatcher, new MarkdownRendererBuilder(), Array.Empty<IPostProcessor>())
    {
    }






    internal MarkdownEngine(MarkdownPipeline pipeline, RendererDispatcher dispatcher, IReadOnlyList<IPostProcessor> postProcessors) : this(pipeline, dispatcher, new MarkdownRendererBuilder(), postProcessors)
    {
    }






    internal MarkdownEngine(MarkdownPipeline pipeline, RendererDispatcher dispatcher, MarkdownRendererBuilder builder, IReadOnlyList<IPostProcessor> postProcessors)
    {
        this.pipeline = pipeline ?? throw new ArgumentNullException(nameof(pipeline));
        this.dispatcher = dispatcher ?? throw new ArgumentNullException(nameof(dispatcher));
        this.builder = builder ?? throw new ArgumentNullException(nameof(builder));
        this.postProcessors = postProcessors ?? throw new ArgumentNullException(nameof(postProcessors));
    }






    public static MarkdownEngine CreateDefault()
    {
        MarkdownRendererBuilder builder = MarkdownRendererBuilder.CreateDefault();
        return new MarkdownEngine(CreateDefaultPipeline(), builder.BuildDispatcher(), builder, builder.BuildPostProcessors());
    }






    public static MarkdownPipeline CreateDefaultPipeline()
    {
        return new MarkdownPipelineBuilder().UseEmphasisExtras().UseAutoIdentifiers(AutoIdentifierOptions.GitHub).UsePipeTables().UseGridTables().UseTaskLists().UseAutoLinks().Build();
    }






    internal static void MergeThemeResources(ResourceDictionary target, ResourceDictionary source)
    {
        foreach (DictionaryEntry entry in source)
        {
            target[entry.Key] = entry.Value;
        }

        foreach (ResourceDictionary mergedDictionary in source.MergedDictionaries)
        {
            target.MergedDictionaries.Add(mergedDictionary);
        }
    }






    public UIElement Render(string markdown, IServiceProvider services, ResourceDictionary? themeResources = null)
    {
        return Render(markdown, services, themeResources, wordWrap: true);
    }

    public UIElement Render(string markdown, IServiceProvider services, ResourceDictionary? themeResources, bool wordWrap)
    {
        ArgumentNullException.ThrowIfNull(markdown);
        ArgumentNullException.ThrowIfNull(services);

        MarkdownDocument document = Markdown.Parse(markdown, pipeline);
        ResourceDictionary effectiveThemeResources = themeResources ?? new ResourceDictionary();
        ResourceDictionary scopedResources = new();
        MergeThemeResources(scopedResources, effectiveThemeResources);

        MarkdownRootPanel root = new() { Resources = scopedResources };

        RenderContext context = new(dispatcher, effectiveThemeResources, scopedResources, services, postProcessors, wordWrap);
        foreach (Markdig.Syntax.Block block in document)
        {
            root.Children.Add(context.RenderBlock(block));
        }

        foreach (IPostProcessor postProcessor in context.PostProcessors)
        {
            postProcessor.Process(root, context);
        }

        return root;
    }






    public FlowDocument RenderFlowDocument(string markdown, IServiceProvider services, ResourceDictionary? themeResources = null)
    {
        return RenderFlowDocument(markdown, services, themeResources, wordWrap: true);
    }






    public FlowDocument RenderFlowDocument(string markdown, IServiceProvider services, ResourceDictionary? themeResources, bool wordWrap)
    {
        ArgumentNullException.ThrowIfNull(markdown);
        ArgumentNullException.ThrowIfNull(services);

        MarkdownDocument document = Markdown.Parse(markdown, pipeline);
        ResourceDictionary effectiveThemeResources = themeResources ?? new ResourceDictionary();
        ResourceDictionary scopedResources = new();
        MergeThemeResources(scopedResources, effectiveThemeResources);

        FlowDocumentRendererDispatcher flowDispatcher = builder.BuildFlowDocumentDispatcher();
        FlowDocument flowDocument = new() { Resources = scopedResources };
        if (!wordWrap)
        {
            flowDocument.PageWidth = double.MaxValue;
        }

        FlowDocumentRenderContext context = new(dispatcher, flowDispatcher, effectiveThemeResources, scopedResources, services, postProcessors, wordWrap);
        foreach (Markdig.Syntax.Block block in document)
        {
            flowDocument.Blocks.Add(context.FlowDispatcher.RenderBlock(block, context));
        }

        return flowDocument;
    }
}
