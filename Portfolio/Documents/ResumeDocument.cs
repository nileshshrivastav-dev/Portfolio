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
    private readonly ResumeDto _model;
    // Keep the existing constructor for callers. The compact layout omits the profile photo.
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
            page.Margin(32);
            page.DefaultTextStyle(text => text.FontSize(9.5f).LineHeight(1.12f));

            page.Content().Row(row =>
            {
                row.Spacing(20);
                row.ConstantItem(178).Column(ComposeSidebar);
                row.RelativeItem().Column(ComposeWork);
            });
        });
    }

    private void ComposeSidebar(ColumnDescriptor column)
    {
        column.Spacing(13);
        var profile = _model.Profile;
        column.Item().Column(header =>
        {
            header.Item().Text(profile.FullName).FontSize(19).Bold();
            header.Item().PaddingBottom(7).Text(profile.Title).FontSize(14);
            Contact(header, "mail", profile.Email, $"mailto:{profile.Email}");
            Contact(header, "tel", profile.Phone, $"tel:{profile.Phone?.Replace(" ", "")}");
            Contact(header, "pin", profile.Location);
            foreach (var link in _model.SocialLinks.Select(l => l.Url).Where(IsWebLink).Distinct())
            {
                var uri = new Uri(link);
                var icon = uri.Host switch
                {
                    "linkedin.com" or "www.linkedin.com" => "in",
                    "github.com" or "www.github.com" => "git",
                    _ => "link"
                };
                Contact(header, icon, uri.Host.Replace("www.", "") + uri.PathAndQuery.TrimEnd('/'), link);
            }
        });

        var summary = string.IsNullOrWhiteSpace(profile.About) ? profile.ShortIntro : profile.About;
        var paragraph = summary?.Split('\n', StringSplitOptions.RemoveEmptyEntries |
            StringSplitOptions.TrimEntries).FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(paragraph))
            Section(column, "Summary", body => body.Item().Text(paragraph));

        if (_model.Educations.Count > 0)
            Section(column, "Education", body =>
            {
                foreach (var education in _model.Educations)
                    body.Item().PreventPageBreak().Element(e => ComposeEducation(e, education));
            });

        if (_model.SkillCategories.Count > 0)
            Section(column, "Skills", body =>
            {
                foreach (var category in _model.SkillCategories)
                {
                    body.Item().PreventPageBreak().Column(group =>
                    {
                        group.Item().Text(category.Name).Bold();
                        group.Item().Text(string.Join(", ", category.Skills.Select(s => s.Name)));
                    });
                }
            });

        if (_model.Certifications.Count > 0)
            Section(column, "Certifications", body =>
            {
                foreach (var cert in _model.Certifications)
                    body.Item().Text($"{cert.Name} — {cert.IssuingOrganization} ({cert.IssueDate:MMM yyyy})");
            });
    }

    private void ComposeWork(ColumnDescriptor column)
    {
        column.Spacing(13);
        if (_model.Experiences.Count > 0)
            Section(column, "Professional Experience", body =>
            {
                foreach (var job in _model.Experiences)
                    body.Item().PreventPageBreak().Element(e => ComposeExperience(e, job));
            });

        if (_model.Projects.Count > 0)
            Section(column, "Projects", body =>
            {
                foreach (var project in _model.Projects)
                    body.Item().PreventPageBreak().Element(e => ComposeProject(e, project));
            });
    }

    private static void Contact(ColumnDescriptor header, string icon, string? value, string? url = null)
    {
        if (string.IsNullOrWhiteSpace(value)) return;
        header.Item().PaddingTop(5).Row(row =>
        {
            row.ConstantItem(16).AlignLeft().PaddingTop(1).Width(10).Svg(Icon(icon));
            row.RelativeItem().Text(text =>
            {
                text.DefaultTextStyle(style => style.FontSize(9));
                if (url == null) text.Span(value);
                else text.Hyperlink(value, url);
            });
        });
    }

    private static void Section(ColumnDescriptor parent, string title, Action<ColumnDescriptor> body)
    {
        parent.Item().EnsureSpace(65).Column(section =>
        {
            section.Item().BorderBottom(1).PaddingBottom(2).Row(row =>
            {
                row.ConstantItem(20).AlignLeft().PaddingTop(1).Width(14).Svg(Icon(title));
                row.RelativeItem().Text(title).FontSize(13).Bold();
            });
            section.Item().PaddingTop(6).Column(items =>
            {
                items.Spacing(8);
                body(items);
            });
        });
    }

    private static string Icon(string name)
    {
        var path = name switch
        {
            "Summary" => "M1 3H19V17H1Z M4 9H8V5H4Z M3 14H9V12H3Z M11 8H17V7H11Z M11 12H17V11H11Z",
            "Education" => "M0 7L10 2L20 7L10 12Z M4 11L10 14L16 11V15L10 18L4 15Z M1 8H2V16H1Z",
            "Skills" => "M6 3L0 10L6 17L8 15L4 10L8 5Z M14 3L20 10L14 17L12 15L16 10L12 5Z M8 19L10 19L13 1L11 1Z",
            "Professional Experience" => "M1 5H6V2H14V5H19V10H12V9H8V10H1Z M8 5H12V4H8Z M1 11H8V13H12V11H19V18H1Z",
            "Projects" => "M0 4H8L10 6H18V8H3L0 16Z M4 9H20L17 17H1Z",
            "mail" => "M1 4H19L10 11Z M1 6L10 13L19 6V17H1Z",
            "tel" => "M2 2L7 1L9 6L6 8Q8 12 12 14L14 11L19 13L18 18Q4 19 2 2Z",
            "pin" => "M10 20Q-4 2 10 1Q24 2 10 20Z M7 8A3 3 0 1 0 13 8A3 3 0 1 0 7 8Z",
            "in" => "M1 1H19V19H1Z M4 8V16H6V8Z M4 4V6H6V4Z M8 8V16H10V12C10 9 14 9 14 12V16H16V11Q16 6 10 9V8Z",
            "git" => "M10 0L20 10L10 20L0 10Z M6 5L9 8V15H11V10L14 13L15 11L7 4Z",
            _ => "M10 2L18 10L10 18L2 10Z"
        };
        return $"<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 20 20' width='20' height='20'><path fill-rule='evenodd' d='{path}'/></svg>";
    }

    private static bool IsWebLink(string? url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri)
        && uri.Scheme is "http" or "https"
        && !(uri.Host is "github.com" or "www.github.com" && uri.AbsolutePath == "/");

    private static void ComposeExperience(IContainer container, ExperienceDto experience)
    {
        container.Column(column =>
        {
            column.Item().Text(experience.JobTitle).FontSize(10).Bold();
            column.Item().Text(experience.CompanyName);
            column.Item().Text(string.Join("  |  ", new[] { experience.DateRange, experience.Location }
                .Where(value => !string.IsNullOrWhiteSpace(value))));
            foreach (var highlight in experience.Highlights)
            {
                column.Item().Row(row =>
                {
                    row.ConstantItem(9).Text("•");
                    row.RelativeItem().Text(highlight);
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
                text.Span(project.Title).FontSize(10).Bold();

                if (IsWebLink(project.GitHubUrl))
                {
                    text.Span("  ");
                    text.Hyperlink("Source code", project.GitHubUrl!)
                        .FontSize(9);
                }

                if (IsWebLink(project.LiveDemoUrl))
                {
                    text.Span("  ");
                    text.Hyperlink("Live demo", project.LiveDemoUrl!)
                        .FontSize(9);
                }
            });

            var overview = project.DescriptionParagraphs.FirstOrDefault();
            column.Item().PaddingTop(2).Text(overview is { Length: <= 340 } ? overview : project.ShortDescription);

            if (project.Technologies.Count > 0)
            {
                column.Item().PaddingTop(1).Text(string.Join(", ", project.Technologies))
                      .FontSize(9.5f);
            }
        });
    }

    private static void ComposeEducation(IContainer container, EducationDto education)
    {
        container.Column(column =>
        {
            column.Item().Text(string.Join(", ", new[] { education.Degree, education.FieldOfStudy }
                .Where(value => !string.IsNullOrWhiteSpace(value)))).FontSize(10).Bold();
            column.Item().Text(education.DateRange).FontSize(10);
            column.Item().Text(text =>
            {
                text.Span(education.Institution);

                if (!string.IsNullOrWhiteSpace(education.Grade))
                {
                    text.Span($"  ·  {education.Grade}");
                }
            });
        });
    }
}
