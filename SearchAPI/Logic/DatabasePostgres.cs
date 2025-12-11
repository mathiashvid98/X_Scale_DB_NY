using System.Collections.Generic;
using System.Threading.Tasks;

namespace Core;

using Npgsql;


public class DatabasePostgres : IDatabase
{
    //private SqliteConnection _connection;
    private NpgsqlConnection _connection;

        private Dictionary<string, int> mWords = null;

        public DatabasePostgres()
        {


            _connection = new NpgsqlConnection(Paths.POSTGRES_DATABASE);

            _connection.Open();


        }

        private void Execute(string sql)
        {
            var cmd = _connection.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }





        // key is the id of the document, the value is number of search words in the document
        public async Task<List<KeyValuePair<int, int>>> GetDocuments(List<int> wordIds)
        {
            var res = new List<KeyValuePair<int, int>>();

            /* Example sql statement looking for doc id's that
               contain words with id 2 and 3
            
               SELECT docId, COUNT(wordId) as count
                 FROM Occ
                WHERE wordId in (2,3)
             GROUP BY docId
             ORDER BY COUNT(wordId) DESC 
             */

            var sql = "SELECT docId, COUNT(wordId) as count FROM Occ where ";
            sql += "wordId in " + AsString(wordIds) + " GROUP BY docId ";
            sql += "ORDER BY count DESC;";

            Console.WriteLine($"GetDocuments: Executing SQL: {sql}");
            var selectCmd = _connection.CreateCommand();
            selectCmd.CommandText = sql;

            using (var reader = await selectCmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var docId = reader.GetInt32(0);
                    var count = reader.GetInt32(1);

                    res.Add(new KeyValuePair<int, int>(docId, count));
                }
            }

            Console.WriteLine($"GetDocuments: Found {res.Count} documents");
            return res;
        }

        private string AsString(List<int> x) => $"({string.Join(',', x)})";



       

        private Dictionary<string, int> GetAllWords()
        {
            Dictionary<string, int> res = new Dictionary<string, int>();

            try
            {
                Console.WriteLine("GetAllWords: Starting to fetch words from database");
                var selectCmd = _connection.CreateCommand();
                selectCmd.CommandText = "SELECT * FROM word";

                using (var reader = selectCmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var id = reader.GetInt32(0);
                        var w = reader.GetString(1);

                        res.Add(w, id);
                    }
                }
                Console.WriteLine($"GetAllWords: Loaded {res.Count} words from database");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetAllWords ERROR: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
            return res;
        }

        public async Task<BEDocument> GetDocDetails(int docId)
        {

            var selectCmd = _connection.CreateCommand();
            selectCmd.CommandText = $"SELECT * FROM document where id = {docId}";

            using (var reader = await selectCmd.ExecuteReaderAsync())
            {
                if (await reader.ReadAsync())
                {
                    var id = reader.GetInt32(0);
                    var url = reader.GetString(1);
                    var idxTime = reader.GetString(2);
                    var creationTime = reader.GetString(3);
                    var snippet = reader.IsDBNull(4) ? "" : reader.GetString(4);

                    return new BEDocument { mId = id, mUrl = url, mIdxTime = idxTime, mCreationTime = creationTime, mSnippet = snippet };
                }
            }
            return null;
        }

        /* Return a list of id's for words; all them among wordIds, but not present in the document
         */
        public async Task<List<int>> getMissing(int docId, List<int> wordIds)
        {
            var sql = "SELECT wordId FROM Occ where ";
            sql += "wordId in " + AsString(wordIds) + " AND docId = " + docId;
            sql += " ORDER BY wordId;";

            var selectCmd = _connection.CreateCommand();
            selectCmd.CommandText = sql;

            List<int> present = new List<int>();

            using (var reader = await selectCmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var wordId = reader.GetInt32(0);
                    present.Add(wordId);
                }
            }
            var result = new List<int>(wordIds);
            foreach (var w in present)
                result.Remove(w);


            return result;
        }

        public async Task<List<string>> WordsFromIds(List<int> wordIds)
        {
            List<string> result = new List<string>();

            if (wordIds.Count == 0)
                return result;
            var sql = "SELECT name FROM Word where ";
            sql += "id in " + AsString(wordIds);

            var selectCmd = _connection.CreateCommand();
            selectCmd.CommandText = sql;
            
            using (var reader = await selectCmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var wordId = reader.GetString(0);
                    result.Add(wordId);
                }
            }
            return result;
        }

        public async Task<(List<int> wordIds, List<string> ignoredWords)> GetWordIds(string[] query)
        {
            Console.WriteLine($"GetWordIds: Searching for words: {string.Join(", ", query)}");
            if (mWords == null)
            {
                Console.WriteLine("GetWordIds: mWords is null, calling GetAllWords()");
                mWords = GetAllWords();
            }
            Console.WriteLine($"GetWordIds: mWords has {mWords?.Count ?? 0} entries");
            
            var res = new List<int>();
            var ignored = new List<string>();

            foreach (var aWord in query)
            {
                if (mWords.ContainsKey(aWord))
                {
                    res.Add(mWords[aWord]);
                    Console.WriteLine($"GetWordIds: Found '{aWord}' with id {mWords[aWord]}");
                }
                else
                {
                    ignored.Add(aWord);
                    Console.WriteLine($"GetWordIds: Word '{aWord}' not found in dictionary");
                }
            }
            Console.WriteLine($"GetWordIds: Returning {res.Count} word IDs, {ignored.Count} ignored");
            return (res, ignored);
        }
}