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
    private const string AccentColor = "#006B66";
    private const string HeadingColor = "#102B46";
    private const string MutedColor = "#30455A";

    private readonly ResumeDto _model;
    // Keep the existing constructor for callers. The ATS layout is text only.
    public ResumeDocument(ResumeDto model, byte[]? photo = null)
    {
        _model = model;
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
            page.Margin(40);
            page.DefaultTextStyle(text => text.FontSize(10.5f).FontColor(HeadingColor).LineHeight(1.25f));

            page.Content().Element(ComposeContent);
            page.Footer().Element(ComposeFooter);
        });
    }

    private void ComposeHeader(IContainer container)
    {
        var profile = _model.Profile;
        container.Column(column =>
        {
            column.Item().Text(profile.FullName).FontSize(26).Bold();
            column.Item().Text(profile.Title).FontSize(13).SemiBold().FontColor(AccentColor);
            var contacts = new[] { profile.Email, profile.Phone, profile.Location };
            column.Item().PaddingTop(5).Text(string.Join("   |   ", contacts.Where(c => !string.IsNullOrWhiteSpace(c))))
                .FontSize(10).FontColor(MutedColor);

            var links = _model.SocialLinks.Select(l => l.Url)
                .Where(IsWebLink).Distinct().ToList();
            if (links.Count > 0)
            {
                column.Item().PaddingTop(2).Text(text =>
                {
                    text.DefaultTextStyle(style => style.FontSize(10).FontColor(AccentColor));
                    for (var i = 0; i < links.Count; i++)
                    {
                        if (i > 0) text.Span("   |   ");
                        text.Hyperlink(links[i].Split("://").Last(), links[i]);
                    }
                });
            }
            column.Item().PaddingTop(10).LineHorizontal(2).LineColor(AccentColor);
        });
    }

    private static bool IsWebLink(string? url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri)
        && uri.Scheme is "http" or "https"
        && !(uri.Host is "github.com" or "www.github.com" && uri.AbsolutePath == "/");

    private void ComposeContent(IContainer container)
    {
        container.Column(column =>
        {
            column.Spacing(14);
            column.Item().Element(ComposeHeader);

            var summary = string.IsNullOrWhiteSpace(_model.Profile.About)
                ? _model.Profile.ShortIntro
                : _model.Profile.About;

            if (!string.IsNullOrWhiteSpace(summary))
            {
                column.Item().Element(c => Section(c, "Professional Summary", inner =>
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
                column.Item().Element(c => Section(c, "Professional Experience", inner =>
                {
                    inner.Spacing(14);

                    foreach (var experience in _model.Experiences)
                    {
                        inner.Item().PreventPageBreak().Element(e => ComposeExperience(e, experience));
                    }
                }));
            }

            if (_model.SkillCategories.Count + _model.Projects.Count + _model.Educations.Count
                + _model.Certifications.Count == 0)
                return;

            if (_model.Experiences.Count > 0)
                column.Item().PageBreak();

            column.Item().Text("Technical Qualifications").FontSize(19).Bold();

            if (_model.SkillCategories.Count > 0)
            {
                column.Item().Element(c => Section(c, "Technical Skills", inner =>
                {
                    inner.Spacing(8);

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

            if (_model.Projects.Count > 0)
            {
                column.Item().Element(c => Section(c, "Selected Projects", inner =>
                {
                    inner.Spacing(14);

                    foreach (var project in _model.Projects)
                    {
                        inner.Item().PreventPageBreak().Element(e => ComposeProject(e, project));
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
                        inner.Item().PreventPageBreak().Element(e => ComposeEducation(e, education));
                    }
                }));
            }

            if (_model.Certifications.Count > 0)
            {
                column.Item().Element(c => Section(c, "Certifications", inner =>
                {
                    inner.Spacing(8);

                    foreach (var certification in _model.Certifications)
                    {
                        inner.Item().Text(text =>
                        {
                            text.Span(certification.Name).SemiBold();
                            text.Span($" — {certification.IssuingOrganization}").FontColor(MutedColor);
                            text.Span($"  ({certification.IssueDate:MMM yyyy})")
                                .FontSize(9.5f).FontColor(MutedColor);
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
                  .FontSize(title == "Professional Experience" ? 15 : 11).Bold().FontColor(AccentColor);

            column.Item().PaddingTop(2).PaddingBottom(6)
                  .LineHorizontal(0.6f).LineColor("#A8C7C8");

            column.Item().Column(body);
        });
    }

    private static void ComposeExperience(IContainer container, ExperienceDto experience)
    {
        container.Column(column =>
        {
            column.Item().Text(text =>
            {
                text.Span(experience.JobTitle).FontSize(12).Bold();
                text.Span($"  |  {experience.CompanyName}").FontSize(11).SemiBold().FontColor(AccentColor);
            });
            column.Item().Text(string.Join("  |  ", new[] { experience.DateRange, experience.Location }
                .Where(value => !string.IsNullOrWhiteSpace(value)))).FontSize(9.5f).FontColor(MutedColor);

            if (experience.Highlights.Count > 0)
            {
                column.Item().PaddingTop(4).Column(bullets =>
                {
                    bullets.Spacing(2);

                    foreach (var highlight in experience.Highlights)
                    {
                        bullets.Item().Text($"•  {highlight}").FontColor(MutedColor);
                    }
                });
            }

            if (experience.Technologies.Count > 0)
            {
                column.Item().PaddingTop(3).Text(text =>
                {
                    text.Span("Technologies:  ").FontSize(9.5f).SemiBold();
                    text.Span(string.Join(", ", experience.Technologies))
                        .FontSize(9.5f).FontColor(MutedColor);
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
                text.Span(project.Title).FontSize(12).Bold();

                if (IsWebLink(project.GitHubUrl))
                {
                    text.Span("  ");
                    text.Hyperlink("Source code", project.GitHubUrl!)
                        .FontSize(9).FontColor(AccentColor);
                }

                if (IsWebLink(project.LiveDemoUrl))
                {
                    text.Span("  ");
                    text.Hyperlink("Live demo", project.LiveDemoUrl!)
                        .FontSize(9).FontColor(AccentColor);
                }
            });

            var overview = project.DescriptionParagraphs.FirstOrDefault();
            column.Item().PaddingTop(4).Text(overview is { Length: <= 340 } ? overview : project.ShortDescription)
                .FontColor(MutedColor);

            if (project.Technologies.Count > 0)
            {
                column.Item().PaddingTop(3).Text(string.Join(", ", project.Technologies))
                      .FontSize(9.5f).FontColor(AccentColor);
            }
        });
    }

    private static void ComposeEducation(IContainer container, EducationDto education)
    {
        container.Column(column =>
        {
            column.Item().Text(string.Join(", ", new[] { education.Degree, education.FieldOfStudy }
                .Where(value => !string.IsNullOrWhiteSpace(value)))).FontSize(12).Bold();
            column.Item().Text(education.DateRange).FontSize(10).FontColor(MutedColor);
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

    private static void ComposeFooter(IContainer container)
    {
        container.PaddingTop(10).BorderTop(0.6f).BorderColor("#A8C7C8").PaddingTop(5)
            .AlignRight().Text(text =>
            {
                text.DefaultTextStyle(style => style.FontSize(9).FontColor(MutedColor));
                text.Span("Page ");
                text.CurrentPageNumber();
                text.Span(" of ");
                text.TotalPages();
            });
    }
}
