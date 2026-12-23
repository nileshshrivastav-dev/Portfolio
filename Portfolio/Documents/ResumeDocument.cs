using Portfolio.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Portfolio.Documents;

/// <summary>
/// Renders the resume PDF from a <see cref="ResumeDto"/>. It takes no services and
/// touches no database, so the layout can be exercised in isolation with a
/// hand-built DTO.
/// </summary>
public class ResumeDocument : IDocument
{
    private const string AccentColor = "#0d6efd";
    private const string HeadingColor = "#1a1a1a";
    private const string MutedColor = "#5a5a5a";

    private readonly ResumeDto _model;
    private readonly byte[]? _photo;

    /// <param name="photo">
    /// Optional profile photo bytes. Read by the caller so this class stays free of
    /// file-system access.
    /// </param>
    public ResumeDocument(ResumeDto model, byte[]? photo = null)
    {
        _model = model;
        _photo = photo;
    }

    public DocumentMetadata GetMetadata() => new()
    {
        Title = $"{_model.Profile.FullName} — Resume",
        Author = _model.Profile.FullName,
        Subject = _model.Profile.Title,
        Keywords = string.Join(", ", _model.SkillCategories.SelectMany(c => c.Skills).Select(s => s.Name)),
        CreationDate = _model.GeneratedAtUtc
    };

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(36);
            page.DefaultTextStyle(text => text.FontSize(10f).FontColor(HeadingColor).LineHeight(1.3f));

            page.Content().Element(ComposeContent);
            page.Footer().Element(ComposeFooter);
        });
    }

    private void ComposeHeader(IContainer container)
    {
        container.Column(column =>
        {
            column.Item().Row(row =>
            {
                if (_photo is not null)
                {
                    row.ConstantItem(64)
                       .Height(64)
                       .Image(_photo)
                       .FitArea();

                    row.ConstantItem(14);
                }

                row.RelativeItem().Column(details =>
                {
                    details.Item()
                           .Text(_model.Profile.FullName)
                           .FontSize(22).SemiBold().FontColor(HeadingColor);

                    details.Item()
                           .PaddingTop(1)
                           .Text(_model.Profile.Title)
                           .FontSize(11).FontColor(AccentColor);

                    details.Item().PaddingTop(5).Text(text =>
                    {
                        text.DefaultTextStyle(style => style.FontSize(8.5f).FontColor(MutedColor));

                        var contactParts = new List<string>();

                        if (!string.IsNullOrWhiteSpace(_model.Profile.Email))
                        {
                            contactParts.Add(_model.Profile.Email);
                        }

                        if (!string.IsNullOrWhiteSpace(_model.Profile.Phone))
                        {
                            contactParts.Add(_model.Profile.Phone!);
                        }

                        if (!string.IsNullOrWhiteSpace(_model.Profile.Location))
                        {
                            contactParts.Add(_model.Profile.Location!);
                        }

                        text.Span(string.Join("  •  ", contactParts));
                    });

                    // Only web links belong here — a mailto: duplicates the email above.
                    var webLinks = _model.SocialLinks
                        .Where(l => l.Url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                        .ToList();

                    if (webLinks.Count > 0)
                    {
                        details.Item().PaddingTop(2).Text(text =>
                        {
                            text.DefaultTextStyle(style => style.FontSize(8.5f).FontColor(AccentColor));

                            for (var i = 0; i < webLinks.Count; i++)
                            {
                                if (i > 0)
                                {
                                    text.Span("  •  ").FontColor(MutedColor);
                                }

                                text.Hyperlink(webLinks[i].Platform, webLinks[i].Url);
                            }
                        });
                    }
                });
            });

            column.Item().PaddingTop(10).LineHorizontal(1.5f).LineColor(AccentColor);
        });
    }

    private void ComposeContent(IContainer container)
    {
        container.Column(column =>
        {
            column.Spacing(16);
            column.Item().Element(ComposeHeader);

            var summary = string.IsNullOrWhiteSpace(_model.Profile.About)
                ? _model.Profile.ShortIntro
                : _model.Profile.About;

            if (!string.IsNullOrWhiteSpace(summary))
            {
                column.Item().Element(c => Section(c, "Summary", inner =>
                {
                    // Only the opening paragraph — the resume is a one-to-two page document.
                    var firstParagraph = summary!
                        .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .FirstOrDefault() ?? summary;

                    inner.Item().Text(firstParagraph).FontColor(MutedColor);
                }));
            }

            if (_model.Experiences.Count > 0)
            {
                column.Item().Element(c => Section(c, "Experience", inner =>
                {
                    inner.Spacing(13);

                    foreach (var experience in _model.Experiences)
                    {
                        inner.Item().Element(e => ComposeExperience(e, experience));
                    }
                }));
            }

            if (_model.Projects.Count > 0)
            {
                column.Item().EnsureSpace(220).Element(c => Section(c, "Selected Projects", inner =>
                {
                    inner.Spacing(14);

                    foreach (var project in _model.Projects)
                    {
                        inner.Item().PreventPageBreak().Element(e => ComposeProject(e, project));
                    }
                }));
            }

            if (_model.SkillCategories.Count > 0)
            {
                column.Item().Element(c => Section(c, "Technical Skills", inner =>
                {
                    inner.Spacing(6);

                    foreach (var category in _model.SkillCategories)
                    {
                        inner.Item().Text(text =>
                        {
                            text.Span($"{category.Name}:  ").SemiBold();
                            text.Span(string.Join(", ", category.Skills.Select(s => s.Name)))
                                .FontColor(MutedColor);
                        });
                    }
                }));
            }

            if (_model.Educations.Count > 0)
            {
                column.Item().Element(c => Section(c, "Education", inner =>
                {
                    inner.Spacing(14);

                    foreach (var education in _model.Educations)
                    {
                        inner.Item().Element(e => ComposeEducation(e, education));
                    }
                }));
            }

            if (_model.Certifications.Count > 0)
            {
                column.Item().Element(c => Section(c, "Certifications", inner =>
                {
                    inner.Spacing(6);

                    foreach (var certification in _model.Certifications)
                    {
                        inner.Item().Text(text =>
                        {
                            text.Span(certification.Name).SemiBold();
                            text.Span($" — {certification.IssuingOrganization}").FontColor(MutedColor);
                            text.Span($"  ({certification.IssueDate:MMM yyyy})")
                                .FontSize(8.5f).FontColor(MutedColor);
                        });
                    }
                }));
            }
        });
    }

    /// <summary>A titled section: small caps heading, hairline rule, then the body.</summary>
    private static void Section(IContainer container, string title, Action<ColumnDescriptor> body)
    {
        container.EnsureSpace(85).Column(column =>
        {
            column.Item()
                  .Text(title.ToUpperInvariant())
                  .FontSize(10).SemiBold().LetterSpacing(0.08f).FontColor(AccentColor);

            column.Item().PaddingTop(2).PaddingBottom(6)
                  .LineHorizontal(0.6f).LineColor("#d8d8d8");

            column.Item().Column(body);
        });
    }

    private static void ComposeExperience(IContainer container, ExperienceDto experience)
    {
        container.Column(column =>
        {
            column.Item().Row(row =>
            {
                row.RelativeItem().Text(text =>
                {
                    text.Span(experience.JobTitle).FontSize(10.5f).SemiBold();
                    text.Span($"  ·  {experience.CompanyName}").FontSize(10.5f).FontColor(AccentColor);
                });

                row.ConstantItem(130).AlignRight().Text(experience.DateRange)
                   .FontSize(8.5f).FontColor(MutedColor);
            });

            if (!string.IsNullOrWhiteSpace(experience.Location))
            {
                column.Item().Text($"{experience.Location}  ·  {experience.Duration}")
                      .FontSize(8.5f).FontColor(MutedColor);
            }

            if (experience.Highlights.Count > 0)
            {
                column.Item().PaddingTop(4).Column(bullets =>
                {
                    bullets.Spacing(2);

                    foreach (var highlight in experience.Highlights)
                    {
                        bullets.Item().Row(row =>
                        {
                            row.ConstantItem(10).Text("•").FontColor(AccentColor);
                            row.RelativeItem().Text(highlight).FontColor(MutedColor);
                        });
                    }
                });
            }

            if (experience.Technologies.Count > 0)
            {
                column.Item().PaddingTop(3).Text(text =>
                {
                    text.Span("Tech:  ").FontSize(8.5f).SemiBold();
                    text.Span(string.Join(", ", experience.Technologies))
                        .FontSize(8.5f).FontColor(MutedColor);
                });
            }
        });
    }

    private static void ComposeProject(IContainer container, ProjectDto project)
    {
        container.Column(column =>
        {
            column.Item().Text(text =>
            {
                text.Span(project.Title).FontSize(10).SemiBold();

                if (!string.IsNullOrWhiteSpace(project.GitHubUrl))
                {
                    text.Span("  ");
                    text.Hyperlink("[source]", project.GitHubUrl!)
                        .FontSize(8).FontColor(AccentColor);
                }

                if (!string.IsNullOrWhiteSpace(project.LiveDemoUrl))
                {
                    text.Span("  ");
                    text.Hyperlink("[live]", project.LiveDemoUrl!)
                        .FontSize(8).FontColor(AccentColor);
                }
            });

            column.Item().PaddingTop(3).Text(project.ShortDescription).FontColor(MutedColor);

            if (project.Technologies.Count > 0)
            {
                column.Item().PaddingTop(3).Text(string.Join(" · ", project.Technologies))
                      .FontSize(8.5f).FontColor(AccentColor);
            }
        });
    }

    private static void ComposeEducation(IContainer container, EducationDto education)
    {
        container.Column(column =>
        {
            column.Item().Row(row =>
            {
                row.RelativeItem().Text(text =>
                {
                    text.Span(education.Degree).FontSize(10).SemiBold();

                    if (!string.IsNullOrWhiteSpace(education.FieldOfStudy))
                    {
                        text.Span($", {education.FieldOfStudy}").FontSize(10);
                    }
                });

                row.ConstantItem(130).AlignRight().Text(education.DateRange)
                   .FontSize(8.5f).FontColor(MutedColor);
            });

            column.Item().Text(text =>
            {
                text.Span(education.Institution).FontColor(AccentColor);

                if (!string.IsNullOrWhiteSpace(education.Grade))
                {
                    text.Span($"  ·  {education.Grade}").FontColor(MutedColor);
                }
            });
        });
    }

    private void ComposeFooter(IContainer container)
    {
        container.PaddingTop(10).Row(row =>
        {
            row.RelativeItem()
               .Text($"Generated {_model.GeneratedAtUtc:d MMM yyyy}")
               .FontSize(8).FontColor(MutedColor);

            row.RelativeItem().AlignRight().Text(text =>
            {
                text.DefaultTextStyle(style => style.FontSize(8).FontColor(MutedColor));
                text.Span("Page ");
                text.CurrentPageNumber();
                text.Span(" of ");
                text.TotalPages();
            });
        });
    }
}
