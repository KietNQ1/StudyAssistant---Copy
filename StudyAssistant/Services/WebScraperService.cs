using BE.DTOs.Courses;
using BE.Services.Interfaces;
using HtmlAgilityPack;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;

namespace BE.Services
{
    public class WebScraperService : IWebScraperService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<WebScraperService> _logger;

        public WebScraperService(IHttpClientFactory httpClientFactory, ILogger<WebScraperService> logger)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
            _logger = logger;
        }

        public async Task<WebPageContentDto> ExtractContentFromUrlAsync(string url)
        {
            try
            {
                if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
                {
                    return new WebPageContentDto
                    {
                        Url = url,
                        Success = false,
                        Error = "Invalid URL format"
                    };
                }

                var response = await _httpClient.GetAsync(uri);

                if (!response.IsSuccessStatusCode)
                {
                    return new WebPageContentDto
                    {
                        Url = url,
                        Success = false,
                        Error = $"HTTP {(int)response.StatusCode}: {response.ReasonPhrase}"
                    };
                }

                var html = await response.Content.ReadAsStringAsync();

                var htmlDoc = new HtmlDocument();
                htmlDoc.LoadHtml(html);

                var titleNode = htmlDoc.DocumentNode.SelectSingleNode("//title");
                var title = titleNode?.InnerText.Trim() ?? uri.Host;

                var metaDesc = htmlDoc.DocumentNode.SelectSingleNode("//meta[@name='description']");
                var description = metaDesc?.GetAttributeValue("description", "") ?? "";

                var content = ExtractMainContent(htmlDoc);
                content = CleanText(content);

                return new WebPageContentDto
                {
                    Url = url,
                    Title = CleanText(title),
                    Description = CleanText(description),
                    Content = content,
                    Success = true,
                    ExtractedAt = DateTime.UtcNow
                };
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, $"HTTP error fetching URL: {url}");
                return new WebPageContentDto
                {
                    Url = url,
                    Success = false,
                    Error = $"Network error: {ex.Message}"
                };
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(ex, $"Timeout fetching URL: {url}");
                return new WebPageContentDto
                {
                    Url = url,
                    Success = false,
                    Error = "Request timeout (30 seconds)"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error extracting content from URL: {url}");
                return new WebPageContentDto
                {
                    Url = url,
                    Success = false,
                    Error = $"Unexpected error: {ex.Message}"
                };
            }
        }

        public async Task<List<WebPageContentDto>> ExtractContentFromUrlsAsync(List<string> urls)
        {
            var tasks = urls.Select(url => ExtractContentFromUrlAsync(url));
            var results = await Task.WhenAll(tasks);
            return results.ToList();
        }

        private string ExtractMainContent(HtmlDocument htmlDoc)
        {
            var contentBuilder = new StringBuilder();

            var nodesToRemove = new[] { "script", "style", "nav", "footer", "header", "aside", "iframe", "noscript" };
            foreach (var tagName in nodesToRemove)
            {
                var nodes = htmlDoc.DocumentNode.SelectNodes($"//{tagName}");
                if (nodes != null)
                {
                    foreach (var node in nodes.ToList())
                    {
                        node.Remove();
                    }
                }
            }

            var contentSelectors = new[]
            {
                "//article",
                "//main",
                "//*[@role='main']",
                "//*[contains(@class, 'content')]",
                "//*[contains(@class, 'article')]",
                "//*[contains(@class, 'post')]",
                "//body"
            };

            HtmlNode? contentNode = null;
            foreach (var selector in contentSelectors)
            {
                contentNode = htmlDoc.DocumentNode.SelectSingleNode(selector);
                if (contentNode != null) break;
            }

            if (contentNode == null)
                contentNode = htmlDoc.DocumentNode.SelectSingleNode("//body");

            if (contentNode != null)
            {
                var meaningfulTags = new[] { "h1", "h2", "h3", "h4", "h5", "h6", "p", "li", "blockquote", "pre", "code" };

                foreach (var tagName in meaningfulTags)
                {
                    var nodes = contentNode.SelectNodes($".//{tagName}");
                    if (nodes != null)
                    {
                        foreach (var node in nodes)
                        {
                            var text = node.InnerText;
                            if (!string.IsNullOrWhiteSpace(text))
                            {
                                if (tagName.StartsWith("h"))
                                {
                                    contentBuilder.AppendLine($"\n## {text.Trim()}\n");
                                }
                                else
                                {
                                    contentBuilder.AppendLine(text.Trim());
                                }
                            }
                        }
                    }
                }
            }

            return contentBuilder.ToString();
        }

        private string CleanText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "";

            text = System.Net.WebUtility.HtmlDecode(text);
            text = Regex.Replace(text, @"\s+", " ");
            text = Regex.Replace(text, @"\n\s*\n\s*\n", "\n\n");
            text = text.Trim();

            return text;
        }
    }
}
