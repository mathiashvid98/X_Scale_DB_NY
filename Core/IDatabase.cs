using System.Collections.Generic;
using System.Threading.Tasks;

namespace Core
{
    public interface IDatabase
    {
        /// <summary>
        /// Get id's for words in [query]. Returns a tuple with (wordIds, ignoredWords).
        /// ignoredWords contains those words from query that are not present in any document.
        /// </summary>
        Task<(List<int> wordIds, List<string> ignoredWords)> GetWordIds(string[] query);

        /// <summary>
        /// Get document by its id
        /// </summary>
        Task<BEDocument> GetDocDetails(int docId);

        /// <summary>
        /// Perform the essential search for documents. It will return
        /// a list of KeyValuePairs - the key is the id of the
        /// document, and value is the number of words from the query
        /// contained in the document.
        /// </summary>
        Task<List<KeyValuePair<int, int>>> GetDocuments(List<int> wordIds);

        /// <summary>
        /// Return all id of words, contained in [wordIds], but not
        /// present in the document with id [docId]
        /// </summary>
        Task<List<int>> getMissing(int docId, List<int> wordIds);

        /// <summary>
        /// Convert a list of word id's to a list of the value of the
        /// words
        /// </summary>
        Task<List<string>> WordsFromIds(List<int> wordIds);
    }
}