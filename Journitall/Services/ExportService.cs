using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Journitall.Models;
using System.Text.RegularExpressions;

namespace Journitall.Services;

public class ExportService
{
    private readonly JournalService _journalService;

    public ExportService(JournalService journalService)
    {
        _journalService = journalService;
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public async Task<byte[]> ExportToPdfAsync(DateTime startDate, DateTime endDate)
    {
        var entries = await _journalService.FilterEntriesAsync(startDate, endDate, null, null);

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(QuestPDF.Helpers.Colors.White);
                page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                page.Header()
                    .Text($"Journal Entries ({startDate:MMM dd, yyyy} - {endDate:MMM dd, yyyy})")
                    .FontSize(20)
                    .Bold()
                    .FontColor(QuestPDF.Helpers.Colors.Blue.Darken2);

                page.Content()
                    .PaddingVertical(1, Unit.Centimetre)
                    .Column(column =>
                    {
                        foreach (var entry in entries)
                        {
                            column.Item().Element(container => RenderEntry(container, entry));
                            column.Item().PaddingTop(0.5f, Unit.Centimetre);
                        }
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                        x.Span(" of ");
                        x.TotalPages();
                    });
            });
        });

        return document.GeneratePdf();
    }

    private void RenderEntry(QuestPDF.Infrastructure.IContainer container, JournalEntry entry)
    {
        container.Border(1).BorderColor(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(15).Column(column =>
        {
            // Date and Title
            column.Item().Row(row =>
            {
                row.RelativeItem().Text(entry.Date.ToString("dddd, MMMM dd, yyyy"))
                    .FontSize(14).Bold().FontColor(QuestPDF.Helpers.Colors.Blue.Medium);
            });

            if (!string.IsNullOrEmpty(entry.Title))
            {
                column.Item().PaddingTop(5).Text(entry.Title)
                    .FontSize(16).Bold();
            }

            // Moods
            var primaryMood = entry.EntryMoods.FirstOrDefault(em => em.IsPrimary);
            if (primaryMood != null)
            {
                column.Item().PaddingTop(10).Text(text =>
                {
                    text.Span("Mood: ").Bold();
                    text.Span($"{primaryMood.Mood.Icon} {primaryMood.Mood.DisplayName}");

                    var secondaryMoods = entry.EntryMoods.Where(em => !em.IsPrimary).ToList();
                    if (secondaryMoods.Any())
                    {
                        text.Span(" | ");
                        text.Span(string.Join(", ", secondaryMoods.Select(em => $"{em.Mood.Icon} {em.Mood.DisplayName}")));
                    }
                });
            }

            // Tags
            if (entry.EntryTags.Any())
            {
                column.Item().PaddingTop(5).Text(text =>
                {
                    text.Span("Tags: ").Bold();
                    text.Span(string.Join(", ", entry.EntryTags.Select(et => et.Tag.Name)));
                });
            }

            // Content
            var cleanContent = StripHtmlTags(entry.Content);
            column.Item().PaddingTop(10).Text(cleanContent)
                .FontSize(11).LineHeight(1.5f);

            // Word Count
            column.Item().PaddingTop(10).AlignRight().Text($"{entry.WordCount} words")
                .FontSize(9).Italic().FontColor(QuestPDF.Helpers.Colors.Grey.Darken1);
        });
    }

    private string StripHtmlTags(string html)
    {
        if (string.IsNullOrEmpty(html))
            return string.Empty;

        return Regex.Replace(html, "<.*?>", string.Empty);
    }
}