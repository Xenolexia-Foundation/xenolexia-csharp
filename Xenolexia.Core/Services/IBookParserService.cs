// Copyright (C) 2016-2026 Husain Alamri (H4n) and Xenolexia Foundation.
// Licensed under the GNU Affero General Public License v3.0 (AGPL-3.0). See LICENSE.

using Xenolexia.Core.Models;

namespace Xenolexia.Core.Services;

/// <summary>
/// Book parser service interface
/// </summary>
public interface IBookParserService
{
    Task<ParsedBook> ParseBookAsync(string filePath);
    Task<Chapter> GetChapterAsync(string filePath, int chapterIndex);
    Task<List<TableOfContentsItem>> GetTableOfContentsAsync(string filePath);
    Task<BookMetadata> GetMetadataAsync(string filePath);
}
