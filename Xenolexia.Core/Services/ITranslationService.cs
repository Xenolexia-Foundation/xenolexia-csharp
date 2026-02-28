// Copyright (C) 2016-2026 Husain Alamri (H4n) and Xenolexia Foundation.
// Licensed under the GNU Affero General Public License v3.0 (AGPL-3.0). See LICENSE.

using Xenolexia.Core.Models;

namespace Xenolexia.Core.Services;

/// <summary>
/// Translation service interface
/// </summary>
public interface ITranslationService
{
    Task<string> TranslateAsync(string text, Language sourceLanguage, Language targetLanguage);
    Task<Dictionary<string, string>> TranslateBatchAsync(List<string> words, Language sourceLanguage, Language targetLanguage);
}
