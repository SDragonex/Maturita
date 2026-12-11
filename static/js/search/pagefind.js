import { createInstance as createPagefind } from '../../pagefind/pagefind.js';

const resultLimit = 12;
const candidateLimit = 24;

function words(text) {
  return text.normalize('NFD').replace(/\p{M}/gu, '').toLocaleLowerCase('cs')
    .match(/[\p{L}\p{N}]+#?/gu) || [];
}

export function createInstance(options) {
  const search = createPagefind({ ...options, ranking: { metaWeights: { title: 6, aliases: 6 } } });
  return {
    ...search,
    async search(query, searchOptions) {
      const response = await search.search(query, searchOptions);
      if (!query || !response?.results.length) return response;

      // Pagefind may fall back to a single letter from an unknown term. Accept
      // typed prefixes but require the whole prefix to occur in the result.
      const terms = words(query);
      const candidates = await Promise.all(response.results.slice(0, candidateLimit).map(async result => {
        const data = await result.data();
        const { title = '', aliases = '' } = data.meta;
        const titleWords = words(`${title} ${aliases}`);
        const matches = haystack => terms.length > 0 && terms.every(term =>
          haystack.some(word => word.startsWith(term))
        );
        const titleMatch = matches(titleWords);
        if (!titleMatch && !matches([...titleWords, ...words(data.raw_content || '')])) return null;
        return { result: { ...result, data: async () => data }, titleMatch };
      }));
      const ranked = candidates.filter(Boolean).sort((a, b) => Number(b.titleMatch) - Number(a.titleMatch));
      return { ...response, results: ranked.slice(0, resultLimit).map(candidate => candidate.result) };
    }
  };
}
