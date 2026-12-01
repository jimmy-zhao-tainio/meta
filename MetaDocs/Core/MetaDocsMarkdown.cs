using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace MetaDocs.Core;

// Markdown used by MetaDocs narratives. Both outputs consume the same block and inline rules.
internal sealed class MetaDocsMarkdown
{
    private static readonly Regex Heading = new(@"^ {0,3}(#{1,6})[ \t]+(.+)$");
    private static readonly Regex Item = new(@"^ {0,3}(?:([-+*])|([0-9]{1,9})[.)])[ \t]+(.*)$");
    private static readonly Regex Fence = new(@"^ {0,3}(`{3,}|~{3,})(.*)$");
    private static readonly Regex Divider = new(@"^:?-{3,}:?$");

    private readonly string[] lines;
    private readonly bool html;
    private readonly StringBuilder result = new();
    private readonly HashSet<string> anchors = new(StringComparer.Ordinal);
    private int nextLine;

    private MetaDocsMarkdown(string markdown, bool html)
    {
        lines = markdown.ReplaceLineEndings("\n").Split('\n');
        this.html = html;
    }

    public static string ToHtml(string markdown) => new MetaDocsMarkdown(markdown, true).Render();
    public static string ToPlainText(string markdown) => new MetaDocsMarkdown(markdown, false).Render();

    private string Render()
    {
        while (nextLine < lines.Length)
        {
            string line = lines[nextLine++];
            if (string.IsNullOrWhiteSpace(line)) continue;
            if (Fence.Match(line) is { Success: true } fence) WriteCode(fence);
            else if (Heading.Match(line) is { Success: true } heading) WriteHeading(heading);
            else if (Item.Match(line) is { Success: true } item) WriteList(item);
            else if (line.Trim() is "---" or "***" or "___") Block(html ? "" : "---", "<hr />", "");
            else if (!TryWriteTable(line)) WriteParagraph(line);
        }
        return html ? result.ToString() : result.ToString().Trim();
    }

    private void Tag(string tag)
    {
        if (html) result.Append(tag).Append('\n');
    }

    private void Block(string text, string open, string close)
    {
        if (html) result.Append(open).Append(text).Append(close).Append('\n');
        else
        {
            SeparatePlainBlocks();
            result.Append(text);
            SeparatePlainBlocks();
        }
    }

    // Retain the paragraph spacing used by the browse and search presenters.
    private void SeparatePlainBlocks()
    {
        if (result.Length == 0) return;
        if (result[^1] != '\n') result.AppendLine();
        if (result.Length < 2 || result[^2] != '\n') result.AppendLine();
    }

    private void WriteParagraph(string line)
    {
        var paragraph = new StringBuilder(line.TrimStart());
        while (nextLine < lines.Length && !string.IsNullOrWhiteSpace(lines[nextLine]) &&
               !Heading.IsMatch(lines[nextLine]) && !Fence.IsMatch(lines[nextLine]) && !Item.IsMatch(lines[nextLine]))
            paragraph.Append('\n').Append(lines[nextLine++].TrimStart());
        string body = Inline(paragraph.ToString().TrimEnd(), html);
        Block(html ? body : body.ReplaceLineEndings(Environment.NewLine), "<p>", "</p>");
    }

    private void WriteCode(Match fence)
    {
        var marker = fence.Groups[1].Value;
        var language = fence.Groups[2].Value.Trim().Split([' ', '\t'])[0];
        int start = nextLine;
        while (nextLine < lines.Length && !ClosesFence(lines[nextLine], marker)) nextLine++;
        var code = string.Join('\n', lines[start..nextLine]);
        if (nextLine > start && nextLine < lines.Length) code += "\n";
        string open = language.Length == 0 ? "<pre><code>" : $"<pre><code class=\"language-{Escape(language)}\">";
        Block(html ? Escape(code) : code.TrimEnd(), open, "</code></pre>");
        if (nextLine < lines.Length) nextLine++;
    }

    private void WriteHeading(Match heading)
    {
        string tag = "h" + heading.Groups[1].Length;
        string title = heading.Groups[2].Value.Trim();
        var slug = Regex.Replace(Inline(title, false).ToLowerInvariant(), @"[^\p{L}\p{Nd}\s_-]", "");
        slug = Regex.Replace(slug.Trim(), @"\s+", "-");
        if (slug.Length == 0) slug = "section";
        string id = slug;
        for (int suffix = 1; !anchors.Add(id); suffix++) id = $"{slug}-{suffix}";
        Block(Inline(title, html), $"<{tag} id=\"{Escape(id)}\">", $"</{tag}>");
    }

    private void WriteList(Match item)
    {
        bool ordered = item.Groups[2].Success;
        int number = ordered ? int.Parse(item.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture) : 0;
        Tag(!ordered ? "<ul>" : number == 1 ? "<ol>" : $"<ol start=\"{number}\">");
        if (!html) SeparatePlainBlocks();
        while (true)
        {
            var value = new StringBuilder(item.Groups[3].Value);
            while (nextLine < lines.Length && lines[nextLine].StartsWith("  ", StringComparison.Ordinal) &&
                   !string.IsNullOrWhiteSpace(lines[nextLine]) && !Item.IsMatch(lines[nextLine]))
                value.Append('\n').Append(lines[nextLine++].TrimStart());
            var body = Inline(value.ToString(), html);
            if (html) Tag($"<li>{body}</li>");
            else result.Append(ordered ? $"{number++}. " : "- ").AppendLine(body.ReplaceLineEndings(Environment.NewLine));
            if (nextLine == lines.Length) break;
            item = Item.Match(lines[nextLine]);
            if (!item.Success || item.Groups[2].Success != ordered) break;
            nextLine++;
        }
        Tag(ordered ? "</ol>" : "</ul>");
        if (!html) SeparatePlainBlocks();
    }

    private bool TryWriteTable(string line)
    {
        if (!line.Contains('|') || nextLine >= lines.Length || !lines[nextLine].Contains('|')) return false;
        string[] headings = Cells(line);
        string[] rules = Cells(lines[nextLine]);
        if (headings.Length != rules.Length || !rules.All(Divider.IsMatch)) return false;

        nextLine++;
        Tag("<table>");
        Tag("<thead>");
        WriteRow(headings, rules, "th");
        Tag("</thead>");
        if (nextLine < lines.Length && lines[nextLine].Contains('|'))
        {
            Tag("<tbody>");
            while (nextLine < lines.Length && lines[nextLine].Contains('|'))
                WriteRow(Cells(lines[nextLine++]), rules, "td");
            Tag("</tbody>");
        }
        Tag("</table>");
        return true;
    }

    private void WriteRow(string[] cells, string[] rules, string tag)
    {
        Tag("<tr>");
        for (int col = 0; col < rules.Length; col++)
        {
            var rule = rules[col];
            string align = rule.StartsWith(':') ? rule.EndsWith(':') ? "center" : "left" :
                rule.EndsWith(':') ? "right" : "";
            var attr = align.Length == 0 ? "" : $" style=\"text-align: {align};\"";
            Block(Inline(col < cells.Length ? cells[col] : "", html), $"<{tag}{attr}>", $"</{tag}>");
        }
        Tag("</tr>");
    }

    private static bool ClosesFence(string line, string marker)
    {
        string trimmed = line.TrimEnd();
        int indent = trimmed.Length - trimmed.TrimStart(' ').Length;
        return indent <= 3 && trimmed.Length - indent >= marker.Length &&
               trimmed.AsSpan(indent).IndexOfAnyExcept(marker[0]) < 0;
    }

    private static string[] Cells(string line)
    {
        string row = line.Trim();
        if (row.StartsWith('|')) row = row[1..];
        if (row.EndsWith('|') && !row.EndsWith(@"\|", StringComparison.Ordinal)) row = row[..^1];
        return Regex.Split(row, @"(?<!\\)\|").Select(cell => cell.Trim()).ToArray();
    }

    private static string Escape(string value) =>
        value.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");

    private static bool SafeLink(string target) =>
        target.Length > 0 && !target.Any(char.IsControl) && !target.Contains('\\') &&
        !target.StartsWith("//", StringComparison.Ordinal) &&
        Uri.TryCreate(target, UriKind.RelativeOrAbsolute, out var uri) &&
        (!uri.IsAbsoluteUri || uri.Scheme is "http" or "https" or "mailto");

    private static string Inline(string text, bool html, int depth = 0)
    {
        var output = new StringBuilder();
        void Literal(string value) => output.Append(html ? Escape(value) : value);
        int start = 0;
        for (int i = 0; i < text.Length;)
        {
            int end = i + 1;
            char ch = text[i];
            string? replacement = null;
            if (ch == '\\' && end < text.Length && text[end] is >= '!' and <= '~' && !char.IsAsciiLetterOrDigit(text[end]))
            {
                replacement = html ? Escape(text[end].ToString()) : text[end].ToString();
                end++;
            }
            else if (ch is '`' or '*' or '_')
            {
                while (end < text.Length && text[end] == ch) end++;
                var marker = text[i..end];
                bool code = ch == '`';
                if (code || (depth < 12 && marker.Length <= 2 && end < text.Length && !char.IsWhiteSpace(text[end]) &&
                            (ch != '_' || i == 0 || !char.IsLetterOrDigit(text[i - 1]))))
                {
                    int close = text.IndexOf(marker, end, StringComparison.Ordinal);
                    while (close >= 0 && (close == end || (code
                               ? close + marker.Length < text.Length && text[close + marker.Length] == ch
                               : char.IsWhiteSpace(text[close - 1]))))
                    {
                        while (close < text.Length && text[close] == ch) close++;
                        close = text.IndexOf(marker, close, StringComparison.Ordinal);
                    }
                    if (close > end)
                    {
                        string body = text[end..close];
                        if (code)
                        {
                            body = body.Replace('\n', ' ');
                            if (body.StartsWith(' ') && body.EndsWith(' ') && body.Trim(' ').Length > 0) body = body[1..^1];
                            if (html) body = Escape(body);
                        }
                        else body = Inline(body, html, depth + 1);
                        string tag = code ? "code" : marker.Length == 2 ? "strong" : "em";
                        replacement = html ? $"<{tag}>{body}</{tag}>" : body;
                        end = close + marker.Length;
                    }
                }
            }
            else if (ch == '[' && depth < 12)
            {
                int labelEnd = text.IndexOf(']', end);
                if (labelEnd >= end && labelEnd + 1 < text.Length && text[labelEnd + 1] == '(')
                {
                    int close = labelEnd + 2;
                    int level = 1;
                    for (; close < text.Length && level > 0; close++)
                    {
                        if (text[close] == '(') level++;
                        if (text[close] == ')') level--;
                    }
                    if (level == 0)
                    {
                        var url = WebUtility.HtmlDecode(text[(labelEnd + 2)..(close - 1)]);
                        var label = Inline(text[end..labelEnd], html, depth + 1);
                        if (SafeLink(url))
                            replacement = html ? $"<a href=\"{Escape(url)}\">{label}</a>" :
                                label.Length == 0 || label == url ? url : $"{label} ({url})";
                        if (replacement is not null) end = close;
                    }
                }
            }
            if (replacement is not null)
            {
                Literal(WebUtility.HtmlDecode(text[start..i]));
                output.Append(replacement);
                start = end;
            }
            i = end;
        }
        Literal(WebUtility.HtmlDecode(text[start..]));
        return output.ToString();
    }
}
